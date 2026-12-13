using System;
using System.Collections.Generic;
using System.Linq;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;
using AITycoon.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace AIMogulMods.ModManager;

internal static class ResearchWriter
{
    private const string Category = "mod";
    private const string MajorKind = "major";
    private const string MinorKind = "minor";
    private const string Scale = "major";
    private const string StageRole = "research";

    private static readonly PlacementSupport Support = PlacementSupport.All;

    private static TechnologyGraph.Group[]? _gameBranches;
    private static ResearchPlan? _plan;
    private static HashSet<string> _blockedForPlayer = new();
    private static HashSet<string> _blockedForRivals = new();

    public static bool HasRun { get; private set; }

    public static IReadOnlyList<PlannedHeading> Headings => _plan?.Headings ?? Array.Empty<PlannedHeading>();

    public static IReadOnlyCollection<string> Blocked(bool isPlayer) => isPlayer ? _blockedForPlayer : _blockedForRivals;

    public static IReadOnlyList<string> IdsOf(string modId) =>
        _plan?.Techs.Where(tech => tech.ModId == modId).Select(tech => tech.Item.Id).ToList() ?? (IReadOnlyList<string>)Array.Empty<string>();

    public static bool IsBlocked(string id, bool isPlayer) => (isPlayer ? _blockedForPlayer : _blockedForRivals).Contains(id);

    public static void AddTo(GameData data)
    {
        HasRun = true;
        if (ModResearch.Registered.Count == 0 || IsWritten(data)) return;
        var items = ResearchSources.Collect(ModResearch.Registered, ManagerLog.Write);
        if (items.Count == 0) return;

        _gameBranches ??= ((TechnologyGraph.Group[])TechnologyGraph.Groups).ToArray();
        var facts = Facts(data, _gameBranches);
        if (facts == null) return;

        var plan = ResearchRules.Build(items, facts, Support);
        var lines = plan.Lines.Select(line => NewLine(data, line, _gameBranches)).ToList();
        var techs = plan.Techs.Select(NewTech).ToList();
        var branches = Branches(_gameBranches, plan);

        foreach (var line in lines) data.researchLines.Add(line);
        foreach (var tech in techs) data.technologies.Add(tech);
        if (plan.Lines.Count > 0) TechnologyGraph.Groups = new Il2CppReferenceArray<TechnologyGraph.Group>(branches);

        _plan = plan;
        _blockedForPlayer = new HashSet<string>(plan.Blocked(true), StringComparer.Ordinal);
        _blockedForRivals = new HashSet<string>(plan.Blocked(false), StringComparer.Ordinal);
        Report(plan);
    }

    private static bool IsWritten(GameData data)
    {
        if (_plan == null || _plan.Techs.Count == 0) return false;
        var first = _plan.Techs[0].Item.Id;
        var techs = data.technologies;
        for (var i = 0; i < techs.Count; i++)
        {
            if (techs[i].id == first) return true;
        }
        return false;
    }

    private static ResearchGameFacts? Facts(GameData data, TechnologyGraph.Group[] branches)
    {
        var techLines = new Dictionary<string, string>(StringComparer.Ordinal);
        var sideTechs = new HashSet<string>(StringComparer.Ordinal);
        var firstTech = "";
        var techs = data.technologies;
        for (var i = 0; i < techs.Count; i++)
        {
            var tech = techs[i];
            techLines[tech.id] = tech.line;
            if (!string.IsNullOrEmpty(tech.parent)) sideTechs.Add(tech.id);
            else if (firstTech.Length == 0 && (tech.prerequisites == null || tech.prerequisites.Length == 0)) firstTech = tech.id;
        }
        if (firstTech.Length == 0)
        {
            ManagerLog.Write(LogLevel.Error, "Mod kit: the game has no first research, so no mod research is added");
            return null;
        }

        var lines = new HashSet<string>(StringComparer.Ordinal);
        var researchLines = data.researchLines;
        for (var i = 0; i < researchLines.Count; i++) lines.Add(researchLines[i].id);

        var branchLines = branches.ToDictionary(
            branch => branch.id,
            branch => (IReadOnlyList<string>)(string[])branch.lines,
            StringComparer.Ordinal);
        return new ResearchGameFacts(techLines, sideTechs, lines, branchLines, firstTech);
    }

    private static ResearchLineDef NewLine(GameData data, PlannedLine line, TechnologyGraph.Group[] branches)
    {
        var host = branches.FirstOrDefault(branch => branch.id == line.BranchId);
        var neighbour = host == null ? ResearchRules.FallbackLineId : ((string[])host.lines).FirstOrDefault();
        var domain = "";
        var researchLines = data.researchLines;
        for (var i = 0; i < researchLines.Count; i++)
        {
            if (researchLines[i].id == neighbour) domain = researchLines[i].domain;
        }
        var name = string.IsNullOrWhiteSpace(line.Name) ? line.LineId : line.Name;
        return new ResearchLineDef { id = line.LineId, nameZh = name, nameEn = name, descriptionZh = name, descriptionEn = name, domain = domain };
    }

    private static TechDef NewTech(PlannedTech planned)
    {
        var item = planned.Item;
        var definitions = new ResearchStageDef[item.Stages.Count];
        var totalDays = 0.0;
        for (var i = 0; i < definitions.Length; i++)
        {
            var stage = item.Stages[i];
            totalDays += stage.WorkDays;
            var stageName = string.IsNullOrWhiteSpace(stage.Name) ? stage.Id : stage.Name;
            definitions[i] = new ResearchStageDef
            {
                id = stage.Id,
                nameZh = stageName,
                nameEn = stageName,
                preferredRole = StageRole,
                kind = stage.Kind,
                legacyIndex = i,
                prerequisites = i == 0 ? new int[0] : new[] { i - 1 },
                requiresCompute = stage.NeedsCompute,
                workDays = stage.WorkDays,
                referenceStaff = stage.Staff,
            };
        }

        var name = string.IsNullOrWhiteSpace(item.Name) ? item.Id : item.Name;
        var description = item.Description ?? "";
        return new TechDef
        {
            id = item.Id,
            nameZh = name,
            nameEn = name,
            category = Category,
            descriptionZh = description,
            descriptionEn = description,
            prerequisites = new[] { planned.After },
            stageDays = totalDays / definitions.Length,
            stageCost = 0,
            gain = 0,
            repeatable = false,
            stages = definitions.Length,
            scale = Scale,
            stageDefinitions = definitions,
            line = planned.LineId,
            kind = planned.IsSide ? MinorKind : MajorKind,
            parent = planned.Parent,
            year = 0,
        };
    }

    private static TechnologyGraph.Group[] Branches(TechnologyGraph.Group[] game, ResearchPlan plan)
    {
        string[] Added(string branchId) => plan.Lines.Where(line => line.BranchId == branchId).Select(line => line.LineId).ToArray();

        var groups = game.Select(branch => Added(branch.id).Length == 0
            ? branch
            : Branch(branch.id, branch.zh, branch.en, ((string[])branch.lines).Concat(Added(branch.id)).ToArray())).ToList();
        groups.AddRange(plan.Branches.Select(branch => Branch(branch.BranchId, branch.Name, branch.Name, Added(branch.BranchId))));
        return groups.ToArray();
    }

    private static TechnologyGraph.Group Branch(string id, string zh, string en, string[] lines) =>
        new() { id = id, zh = zh, en = en, lines = new Il2CppStringArray(lines) };

    private static void Report(ResearchPlan plan)
    {
        foreach (var skip in plan.Skipped) ManagerLog.Write(LogLevel.Warn, $"{skip.ModId}: research {skip.Id} was not added, {skip.Reason}");
        foreach (var move in plan.Moved) ManagerLog.Write(LogLevel.Info, $"{move.ModId}: research {move.Id} was moved, {move.Reason}");
        if (plan.Techs.Count > 0)
            ManagerLog.Write(LogLevel.Info, $"Mod kit: added {plan.Techs.Count} research and {plan.Lines.Count} lines; a save with any of them researched loads only while their mods are installed");
    }
}

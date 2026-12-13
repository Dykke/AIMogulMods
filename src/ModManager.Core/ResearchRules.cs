using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal static class ResearchRules
{
    public const string ModsBranchId = "mods";
    public const string ModsBranchName = "Mods";
    public const string FallbackLineId = "training";
    public const string FallbackBranchId = "efficiency";

    public static ResearchPlan Build(IReadOnlyList<(string ModId, ResearchItem Item)> items, ResearchGameFacts game, PlacementSupport support) =>
        new Builder(game, support).Build(items);

    private sealed class Builder
    {
        private readonly ResearchGameFacts _game;
        private readonly PlacementSupport _support;
        private readonly List<PlannedTech> _techs = new();
        private readonly List<PlannedLine> _lines = new();
        private readonly List<PlannedBranch> _branches = new();
        private readonly List<ResearchSkip> _skipped = new();
        private readonly List<ResearchSkip> _moved = new();
        private readonly Dictionary<string, PlannedTech> _planned = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _lineOwners = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _branchOwners = new(StringComparer.Ordinal);

        public Builder(ResearchGameFacts game, PlacementSupport support)
        {
            _game = game;
            _support = support;
        }

        public ResearchPlan Build(IReadOnlyList<(string ModId, ResearchItem Item)> items)
        {
            var waiting = Accepted(items.OrderBy(entry => entry.ModId, StringComparer.Ordinal));
            while (waiting.Count > 0)
            {
                if (!AddNext(waiting)) AddFirstWaiting(waiting);
            }
            return new ResearchPlan(_techs, _lines, _branches, Headings(), _skipped, _moved);
        }

        private List<(string ModId, ResearchItem Item)> Accepted(IEnumerable<(string ModId, ResearchItem Item)> items)
        {
            var accepted = new List<(string ModId, ResearchItem Item)>();
            var ids = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (modId, item) in items)
            {
                var problem = ShapeProblem(item)
                    ?? (ids.TryGetValue(item.Id, out var owner) ? $"the id is already used by {owner}" : null);
                if (problem != null)
                {
                    Skip(modId, item, problem);
                    continue;
                }
                ids.Add(item.Id, modId);
                accepted.Add((modId, item));
            }
            return accepted;
        }

        private string? ShapeProblem(ResearchItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Id)) return "it has no id";
            if (_game.TechLines.ContainsKey(item.Id)) return "the game already has this id";
            if (item.Place == null) return "it has no place";
            if (item.Stages is not { Count: > 0 }) return "it has no stages";
            if (item.Stages.Any(stage => stage == null || !(stage.WorkDays > 0) || double.IsInfinity(stage.WorkDays)))
                return "a stage has no work days";
            if (item.Stages.Any(stage => string.IsNullOrWhiteSpace(stage.Id))) return "a stage has no id";
            if (item.Stages.Select(stage => stage.Id).Distinct(StringComparer.Ordinal).Count() != item.Stages.Count) return "two stages share an id";
            if (item.Stages.Any(stage => stage.Staff < 1)) return "a stage needs no staff";
            return null;
        }

        private static string AfterOf(ResearchItem item) =>
            item.Place.Kind == ResearchPlaceKind.Under ? item.Place.MajorId ?? "" : item.After ?? "";

        private bool AddNext(List<(string ModId, ResearchItem Item)> waiting)
        {
            for (var at = 0; at < waiting.Count; at++)
            {
                var (modId, item) = waiting[at];
                var after = AfterOf(item);
                if (after.Length > 0 && !_game.TechLines.ContainsKey(after) && !_planned.ContainsKey(after)) continue;
                waiting.RemoveAt(at);
                Add(modId, item, after);
                return true;
            }
            return false;
        }

        private void AddFirstWaiting(List<(string ModId, ResearchItem Item)> waiting)
        {
            var (modId, item) = waiting[0];
            waiting.RemoveAt(0);
            var missing = AfterOf(item);
            var freed = item.Place.Kind == ResearchPlaceKind.Under
                ? item with { Place = ResearchPlace.ExistingLine(FallbackLineId), After = "" }
                : item with { After = "" };
            Add(modId, freed, "", $"comes after {missing}, which is not in the game or was not added, so it hangs from the first research");
        }

        private void Add(string modId, ResearchItem item, string after, string? movedWhy = null)
        {
            var isUnder = item.Place.Kind == ResearchPlaceKind.Under;
            var problem = isUnder
                ? SideProblem(item)
                : IsSide(after) ? $"comes after {after}, which is side research" : NameProblem(item.Place);
            string? why = null;
            var place = item.Place;
            if (problem == null && !isUnder)
            {
                place = Settled(modId, Fitted(item.Place, after, out why), after, out var clash);
                why = clash ?? why;
            }
            if (problem != null)
            {
                Skip(modId, item, problem);
                return;
            }

            var isSide = isUnder && _support.SideResearch;
            if (isUnder && !isSide) why = $"the screen has no side research, so it is a major after {after}";
            var lineId = isUnder ? LineOf(after) : place.LineId;
            if (!isUnder) Claim(modId, place);
            var link = after.Length > 0 ? after : _game.FirstTech;
            var tech = new PlannedTech(modId, item, lineId, link, isSide ? after : "", isSide);
            _techs.Add(tech);
            _planned.Add(item.Id, tech);
            why = movedWhy ?? why;
            if (why != null) _moved.Add(new ResearchSkip(modId, item.Id, why));
        }

        private ResearchPlace Fitted(ResearchPlace asked, string after, out string? why)
        {
            why = null;
            if (asked.Kind == ResearchPlaceKind.ExistingLine) return asked;
            if (!_support.NewLines)
            {
                why = "the screen cannot take a new line, so it joins one of the game's";
                return ResearchPlace.ExistingLine(after.Length > 0 ? LineOf(after) : FallbackLineId);
            }
            if (asked.Kind == ResearchPlaceKind.NewLine) return asked;
            if (!_support.ExtraBranches)
            {
                why = "the screen cannot take another branch, so its line sits under one of the game's";
                return ResearchPlace.NewLine(BranchOf(after), asked.LineId, asked.LineName);
            }
            if (asked.Kind == ResearchPlaceKind.OwnBranch
                && !_branchOwners.ContainsKey(asked.BranchId)
                && _branches.Count(branch => branch.BranchId != ModsBranchId) >= _support.MaxExtraBranches - 1)
            {
                why = "the screen has no room for another branch of its own, so its line sits under Mods";
                return ResearchPlace.ModsBranch(asked.LineId, asked.LineName);
            }
            return asked;
        }

        private string BranchOf(string after)
        {
            if (after.Length == 0) return FallbackBranchId;
            var lineId = LineOf(after);
            return _lines.FirstOrDefault(line => line.LineId == lineId)?.BranchId
                ?? _game.BranchLines.FirstOrDefault(branch => branch.Value.Contains(lineId)).Key
                ?? FallbackBranchId;
        }

        private string LineOf(string techId) =>
            _planned.TryGetValue(techId, out var tech) ? tech.LineId : _game.TechLines[techId];

        private bool IsSide(string techId) =>
            _planned.TryGetValue(techId, out var tech) ? tech.IsSide : _game.SideTechs.Contains(techId);

        private string? SideProblem(ResearchItem item)
        {
            var major = item.Place.MajorId;
            if (string.IsNullOrWhiteSpace(major)) return "side research names no major";
            if (IsSide(major)) return $"{major} is side research itself";
            if (!string.IsNullOrEmpty(item.After) && item.After != major) return "side research comes after its major only";
            return null;
        }

        private static string? NameProblem(ResearchPlace place)
        {
            if (string.IsNullOrWhiteSpace(place.LineId)) return "it names no line";
            var needsBranch = place.Kind is ResearchPlaceKind.NewLine or ResearchPlaceKind.OwnBranch;
            return needsBranch && string.IsNullOrWhiteSpace(place.BranchId) ? "it names no branch" : null;
        }

        private ResearchPlace Settled(string modId, ResearchPlace place, string after, out string? why)
        {
            why = null;
            var lineId = place.LineId;
            if (place.Kind == ResearchPlaceKind.ExistingLine)
            {
                if (_game.Lines.Contains(lineId) || _lineOwners.ContainsKey(lineId)) return place;
                why = $"the game has no line {lineId}, so it joins one of the game's";
                return ResearchPlace.ExistingLine(after.Length > 0 ? LineOf(after) : FallbackLineId);
            }
            if (_game.Lines.Contains(lineId) || _lineOwners.TryGetValue(lineId, out var lineOwner) && lineOwner != modId)
            {
                why = $"the line {lineId} is already there, so it joins it";
                return ResearchPlace.ExistingLine(lineId);
            }
            if (place.Kind == ResearchPlaceKind.NewLine && !_game.BranchLines.ContainsKey(place.BranchId))
            {
                why = $"the game has no branch {place.BranchId}, so its line sits under another";
                return ResearchPlace.NewLine(BranchOf(after), lineId, place.LineName);
            }
            if (place.Kind == ResearchPlaceKind.OwnBranch && IsBranchTaken(modId, place.BranchId))
            {
                why = $"the branch id {place.BranchId} is taken, so its line sits under Mods";
                return ResearchPlace.ModsBranch(lineId, place.LineName);
            }
            return place;
        }

        private bool IsBranchTaken(string modId, string branchId) =>
            branchId == ModsBranchId
            || _game.BranchLines.ContainsKey(branchId)
            || _branchOwners.TryGetValue(branchId, out var owner) && owner != modId;

        private void Claim(string modId, ResearchPlace place)
        {
            if (place.Kind == ResearchPlaceKind.ExistingLine) return;
            if (!_lineOwners.TryAdd(place.LineId, modId)) return;
            var branchId = place.Kind == ResearchPlaceKind.ModsBranch ? ModsBranchId : place.BranchId;
            if (place.Kind == ResearchPlaceKind.ModsBranch) AddBranch(modId, ModsBranchId, ModsBranchName);
            if (place.Kind == ResearchPlaceKind.OwnBranch) AddBranch(modId, branchId, place.BranchName);
            _lines.Add(new PlannedLine(place.LineId, place.LineName, branchId));
        }

        private void AddBranch(string modId, string branchId, string name)
        {
            if (_branchOwners.TryAdd(branchId, modId)) _branches.Add(new PlannedBranch(branchId, name));
        }

        private List<PlannedHeading> Headings() =>
            _branches.Select(branch => new PlannedHeading(_techs.First(tech => IsIn(tech, branch.BranchId)).Item.Id, branch.Name)).ToList();

        private bool IsIn(PlannedTech tech, string branchId) =>
            _lines.Any(line => line.LineId == tech.LineId && line.BranchId == branchId);

        private void Skip(string modId, ResearchItem item, string reason) => _skipped.Add(new ResearchSkip(modId, item.Id, reason));
    }
}

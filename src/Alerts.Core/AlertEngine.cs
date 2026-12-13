using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AIMogulMods.Alerts.Core;

public sealed class AlertEngine
{
    private const string CashSubject = "cash";

    private readonly HashSet<(AlertKind Kind, string Id)> _said = new();
    private GameSnapshot? _previous;
    private bool? _isBehind;

    public IReadOnlyList<Alert> Check(GameSnapshot now, AlertSettings settings)
    {
        if (_previous != null && (now.GameId != _previous.GameId || now.Day < _previous.Day)) Reset();
        var before = _previous;
        if (before != null && now.Day == before.Day) return Array.Empty<Alert>();
        _previous = now;

        var found = new List<Alert>();
        Hold(AlertKind.NoResearch, NoResearch(now.Research), settings, found);
        Hold(AlertKind.ModelNotInPlan, NotInPlan(now.Models), settings, found);
        Hold(AlertKind.ModelNotOnApi, NotOnApi(now.Models), settings, found);
        Hold(AlertKind.LowCash, LowCash(now, settings), settings, found);
        Hold(AlertKind.ServersShort, Named(AlertKind.ServersShort, now.ShortPools), settings, found);
        Hold(AlertKind.ApiContractsNotServed, Named(AlertKind.ApiContractsNotServed, now.UnservedContracts), settings, found);
        Hold(AlertKind.PlanWithoutModel, Named(AlertKind.PlanWithoutModel, now.PlansWithoutModel), settings, found);
        if (before != null) found.AddRange(Events(before, now).Where(a => settings.ModeOf(a.Kind) != AlertMode.Off));
        var overtaking = Overtaking(now);
        if (overtaking != null && settings.ModeOf(overtaking.Kind) != AlertMode.Off) found.Add(overtaking);
        return found;
    }

    public void Baseline(GameSnapshot now)
    {
        Reset();
        _previous = now;
        _isBehind = IsBehind(now);
    }

    public void Reset()
    {
        _said.Clear();
        _previous = null;
        _isBehind = null;
    }

    private void Hold(AlertKind kind, IReadOnlyList<Alert>? current, AlertSettings settings, List<Alert> found)
    {
        if (settings.ModeOf(kind) == AlertMode.Off)
        {
            _said.RemoveWhere(s => s.Kind == kind);
            return;
        }
        if (current == null) return;

        var ids = current.Select(a => a.SubjectId).ToHashSet();
        _said.RemoveWhere(s => s.Kind == kind && !ids.Contains(s.Id));
        found.AddRange(current.Where(a => _said.Add((kind, a.SubjectId))));
    }

    private static IEnumerable<Alert> Events(GameSnapshot before, GameSnapshot now)
    {
        foreach (var fact in Added(before.FinishedResearch, now.FinishedResearch, f => f.Id))
            yield return new Alert(AlertKind.ResearchFinished, fact.Id, fact.Name);

        var training = before.Models?.Where(m => m.Stage == ModelStage.Training).Select(m => m.Id).ToHashSet();
        foreach (var model in now.Models ?? Array.Empty<ModelFact>())
        {
            if (training == null || !training.Contains(model.Id)) continue;
            if (model.Stage is ModelStage.Evaluating or ModelStage.OnSale)
                yield return new Alert(AlertKind.TrainingFinished, model.Id, model.Name);
        }

        var building = before.Sites?.Where(s => s.IsBuilding).Select(s => s.Id).ToHashSet();
        foreach (var site in now.Sites ?? Array.Empty<SiteFact>())
        {
            if (building != null && !site.IsBuilding && building.Contains(site.Id))
                yield return new Alert(AlertKind.ConstructionFinished, site.Id, site.Name);
        }
        foreach (var fact in now.FabBuilt)
            yield return new Alert(AlertKind.ConstructionFinished, fact.Id, fact.Name);
        foreach (var fact in now.DesignsDone)
            yield return new Alert(AlertKind.ChipDesignFinished, fact.Id, fact.Name);
        foreach (var fact in now.AppIncidents)
            yield return new Alert(AlertKind.AppIncident, fact.Id, fact.Name);
        foreach (var fact in now.AppNews)
            yield return new Alert(AlertKind.AppFrontier, fact.Id, fact.Name);

        foreach (var fact in Added(before.BuyoutOffers, now.BuyoutOffers, f => f.Id))
            yield return new Alert(AlertKind.BuyoutOffer, fact.Id, fact.Name);
        foreach (var fact in Added(before.RelayOffers, now.RelayOffers, f => f.Id))
            yield return new Alert(AlertKind.RelayOffer, fact.Id, fact.Name);
    }

    private Alert? Overtaking(GameSnapshot now)
    {
        var isBehind = IsBehind(now);
        if (isBehind == null) return null;
        var wasAhead = _isBehind == false;
        _isBehind = isBehind;
        if (!wasAhead || isBehind == false) return null;

        var top = now.RivalModels!.OrderByDescending(r => r.Score).First();
        return new Alert(AlertKind.RivalModelAhead, top.Id, top.Name);
    }

    private static bool? IsBehind(GameSnapshot now) =>
        now.PlayerBestScore is { } best && now.RivalModels != null ? now.RivalModels.Any(r => r.Score > best) : null;

    private static IEnumerable<T> Added<T>(IReadOnlyList<T>? before, IReadOnlyList<T>? now, Func<T, string> id)
    {
        if (before == null || now == null) return Enumerable.Empty<T>();
        var known = before.Select(id).ToHashSet();
        return now.Where(item => !known.Contains(id(item)));
    }

    private static IReadOnlyList<Alert>? NoResearch(IReadOnlyList<ResearchFact>? research)
    {
        if (research == null) return null;
        if (research.Any(r => !r.IsPaused)) return Array.Empty<Alert>();
        return new[] { new Alert(AlertKind.NoResearch, "research", "research") };
    }

    private static IReadOnlyList<Alert>? NotInPlan(IReadOnlyList<ModelFact>? models) =>
        models?.Where(m => m.Stage == ModelStage.OnSale && !m.IsInPlan)
            .Select(m => new Alert(AlertKind.ModelNotInPlan, m.Id, m.Name))
            .ToList();

    private static IReadOnlyList<Alert>? NotOnApi(IReadOnlyList<ModelFact>? models)
    {
        if (models == null) return null;
        var onSale = models.Where(m => m.Stage == ModelStage.OnSale).ToList();
        if (!onSale.Any(m => m.IsApiOn)) return Array.Empty<Alert>();
        return onSale.Where(m => !m.IsApiOn).Select(m => new Alert(AlertKind.ModelNotOnApi, m.Id, m.Name)).ToList();
    }

    private static IReadOnlyList<Alert>? Named(AlertKind kind, IReadOnlyList<NamedFact>? facts) =>
        facts?.Select(f => new Alert(kind, f.Id, f.Name)).ToList();

    private static IReadOnlyList<Alert> LowCash(GameSnapshot now, AlertSettings settings)
    {
        var subject = RunwaySubject(now, settings.MonthsBelow);
        if (subject == null && settings.CashBelow > 0 && now.Cash < settings.CashBelow)
            subject = "under $" + settings.CashBelow.ToString("N0", CultureInfo.InvariantCulture);
        return subject == null ? Array.Empty<Alert>() : new[] { new Alert(AlertKind.LowCash, CashSubject, subject) };
    }

    private static string? RunwaySubject(GameSnapshot now, double monthsBelow)
    {
        if (monthsBelow <= 0) return null;
        if (now.Cash < 0) return "below zero";

        var outflow = now.LastMonthCost - now.LastMonthRevenue;
        if (outflow <= 0) return null;

        var months = now.Cash / outflow;
        if (months >= monthsBelow) return null;
        var whole = Math.Floor(months);
        if (whole < 1) return "less than a month left";
        if (whole < 2) return "about 1 month left";
        return $"about {whole.ToString("0", CultureInfo.InvariantCulture)} months left";
    }
}

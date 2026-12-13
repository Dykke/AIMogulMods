using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.Alerts.Core.Tests;

internal static class Snapshots
{
    public static GameSnapshot Quiet(long day) => new(
        "g1", day, 10_000_000, 0, 0,
        new[] { new ResearchFact("r1", false) }, Array.Empty<NamedFact>(),
        Array.Empty<ModelFact>(), Array.Empty<NamedFact>(),
        Array.Empty<NamedFact>(), Array.Empty<NamedFact>(),
        Array.Empty<NamedFact>(), Array.Empty<NamedFact>(),
        Array.Empty<SiteFact>(), Array.Empty<RivalFact>(), null,
        Array.Empty<NamedFact>(), Array.Empty<NamedFact>(),
        Array.Empty<NamedFact>(), Array.Empty<NamedFact>());

    public static GameSnapshot Idle(long day) => Quiet(day) with { Research = Array.Empty<ResearchFact>() };

    public static ModelFact Model(string id, bool isInPlan = true, bool isApiOn = false, ModelStage stage = ModelStage.OnSale) =>
        new(id, id, stage, isInPlan, isApiOn);

    public static AlertSettings With(AlertKind kind, AlertMode mode) =>
        AlertSettings.Default with { Modes = new Dictionary<AlertKind, AlertMode> { [kind] = mode } };

    public static AlertKind[] Kinds(IEnumerable<Alert> alerts) => alerts.Select(a => a.Kind).ToArray();

    public static string[] Ids(IEnumerable<Alert> alerts) => alerts.Select(a => a.SubjectId).ToArray();
}

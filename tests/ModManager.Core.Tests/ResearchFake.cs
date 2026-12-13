using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core.Tests;

internal static class ResearchFake
{
    public static ResearchGameFacts Game() => new(
        new Dictionary<string, string> { ["distributed"] = "training", ["distributed_tuning"] = "training", ["transformer"] = "base" },
        new[] { "distributed_tuning" },
        new[] { "base", "data", "efficiency", "training", "agent", "safety" },
        new Dictionary<string, IReadOnlyList<string>>
        {
            ["foundation"] = new[] { "base", "data" },
            ["efficiency"] = new[] { "efficiency", "training" },
            ["agents"] = new[] { "agent", "safety" },
        },
        "transformer");

    public static ResearchItem Item(string id, ResearchPlace place, string after = "", double workDays = 30) =>
        new(id, id, "", place, new[] { new ResearchStageSpec(id + "_1", "Stage", workDays, 2) }) { After = after };
}

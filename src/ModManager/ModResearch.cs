using System;
using System.Collections.Generic;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;

namespace AIMogulMods.ModManager;

public static class ModResearch
{
    private static readonly List<(string ModId, Func<IReadOnlyList<ResearchItem>> Items)> Sources = new();

    internal static IReadOnlyList<(string ModId, Func<IReadOnlyList<ResearchItem>> Items)> Registered => Sources;

    public static void Register(string modId, Func<IReadOnlyList<ResearchItem>> items)
    {
        if (string.IsNullOrWhiteSpace(modId) || items == null)
        {
            ManagerLog.Write(LogLevel.Warn, "Mod kit: research refused, it needs a mod id and a list");
            return;
        }
        Sources.Add((modId, items));
        if (ResearchWriter.HasRun)
            ManagerLog.Write(LogLevel.Warn, $"{modId}: research registered after the game loaded its data, it appears only after the next load of that data");
    }

    public static bool IsDone(Simulation sim, Company company, string id) => sim.HasTech(company, id);
}

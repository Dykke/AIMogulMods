using System;
using System.Collections.Generic;
using System.Linq;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;

namespace AIMogulMods.ModManager;

public static class ModRemoval
{
    private static readonly object Gate = new();
    private static readonly Dictionary<string, (string[] ResearchIds, Action<Simulation>? Cleanup)> Registered = new(StringComparer.Ordinal);

    public static void Register(string modId, IReadOnlyList<string> researchIds, Action<Simulation>? cleanup)
    {
        if (string.IsNullOrWhiteSpace(modId))
        {
            ManagerLog.Write(LogLevel.Warn, "Mod kit: a removal cleanup was refused, it needs a mod id");
            return;
        }
        var ids = (researchIds ?? Array.Empty<string>()).Where(id => !string.IsNullOrWhiteSpace(id)).ToArray();
        lock (Gate) Registered[modId] = (ids, cleanup);
    }

    internal static bool IsRegistered(string modId)
    {
        lock (Gate) return Registered.ContainsKey(modId);
    }

    internal static IReadOnlyList<string> ResearchOf(string modId)
    {
        lock (Gate) return Registered.TryGetValue(modId, out var entry) ? entry.ResearchIds : Array.Empty<string>();
    }

    internal static Action<Simulation>? CleanupOf(string modId)
    {
        lock (Gate) return Registered.TryGetValue(modId, out var entry) ? entry.Cleanup : null;
    }
}

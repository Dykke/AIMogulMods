using System;
using System.Collections.Generic;
using System.Linq;
using AIMogulMods.ModManager.Core;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace AIMogulMods.ModManager;

internal static class PatchList
{
    private static bool _isFailureLogged;
    private static string _lastSummary = "";

    public static IReadOnlyList<PatchedMethod>? Read()
    {
        try
        {
            var patched = Harmony.GetAllPatchedMethods()
                .Select(method => new PatchedMethod($"{method.DeclaringType?.Name}.{method.Name}", Harmony.GetPatchInfo(method)?.Owners.ToList() ?? new List<string>()))
                .ToList();
            LogSummary(patched);
            return patched;
        }
        catch (Exception e)
        {
            if (!_isFailureLogged) ManagerLog.Write(LogLevel.Warn, $"Patch list: Harmony's list of patched methods could not be read: {e.Message}");
            _isFailureLogged = true;
            return null;
        }
    }

    public static IReadOnlyDictionary<string, string> OwnerNames()
    {
        var names = new Dictionary<string, string>();
        foreach (var plugin in IL2CPPChainloader.Instance.Plugins.Values) names[plugin.Metadata.GUID] = plugin.Metadata.Name;
        foreach (var mod in Plugin.Instance.Registry.Mods) names[mod.Info.Id] = mod.Info.Name;
        names[Plugin.Guid] = Plugin.Name;
        return names;
    }

    private static void LogSummary(IReadOnlyList<PatchedMethod> patched)
    {
        var shared = PatchOwners.Shared(patched, OwnerNames());
        var summary = $"Patch list: {patched.Count} game methods patched, {shared.Count} by more than one mod"
            + string.Concat(shared.Select(m => $"; {m.Method}: {string.Join(", ", m.Owners)}"));
        if (summary == _lastSummary) return;
        _lastSummary = summary;
        ManagerLog.Write(LogLevel.Info, summary);
    }
}

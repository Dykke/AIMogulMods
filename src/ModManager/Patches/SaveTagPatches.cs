using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Ui;
using AITycoon.Core;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class SaveTagPatches
{
    private static bool _hasLoggedSaveFailure;
    private static bool _hasLoggedListFailure;
    private static bool _hasLoggedDeleteFailure;
    private static bool _hasLoggedLoadFailure;

    public static void Apply(Harmony harmony)
    {
        Patch(harmony, typeof(SaveStore), nameof(SaveStore.Save), nameof(SavePostfix));
        Patch(harmony, typeof(SaveSlots), nameof(SaveSlots.List), nameof(ListPostfix));
        PatchPrefix(harmony, typeof(SaveStore), nameof(SaveStore.Load), nameof(LoadPrefix));
        Patch(harmony, typeof(SaveSlots), nameof(SaveSlots.Delete), nameof(DeletePostfix));
    }

    private static void Patch(Harmony harmony, Type target, string method, string postfix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(target, method);
            if (original == null)
            {
                log.LogWarning($"Modded runs: {target.Name}.{method} not found, that part of the tag is off");
                return;
            }
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(SaveTagPatches), postfix));
            log.LogInfo($"Modded runs: patched {target.Name}.{method}");
        }
        catch (Exception e)
        {
            log.LogError($"Modded runs: patching {target.Name}.{method} failed, that part of the tag is off: {e}");
        }
    }

    private static void PatchPrefix(Harmony harmony, Type target, string method, string prefix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(target, method);
            if (original == null)
            {
                log.LogWarning($"Modded runs: {target.Name}.{method} not found, the missing mod warning is off");
                return;
            }
            harmony.Patch(original, prefix: new HarmonyMethod(typeof(SaveTagPatches), prefix));
            log.LogInfo($"Modded runs: patched {target.Name}.{method} (before)");
        }
        catch (Exception e)
        {
            log.LogError($"Modded runs: patching {target.Name}.{method} failed, the missing mod warning is off: {e}");
        }
    }

    private static void LoadPrefix(string path)
    {
        try
        {
            var running = Plugin.Instance.Registry.RunningIds().Concat(UnmanagedPlugins.IdsOf(LoadedPlugins.Unmanaged())).ToList();
            var missing = ModdedRuns.MissingMods(path, running);
            if (missing.Count > 0) LoadWarning.Queue(missing);
        }
        catch (Exception e)
        {
            if (_hasLoggedLoadFailure) return;
            _hasLoggedLoadFailure = true;
            Plugin.Instance.Log.LogError($"Modded runs: checking a save's mods before loading failed, no warning is shown: {e}");
        }
    }

    private static void SavePostfix(string path)
    {
        try
        {
            var wasModded = ModdedRuns.IsModded(path);
            var mods = Plugin.Instance.Registry.RunningLabels().Concat(UnmanagedPlugins.LabelsOf(LoadedPlugins.Unmanaged())).ToList();
            if (!ModdedRuns.Write(path, mods, DateTime.UtcNow) || wasModded) return;
            Plugin.Instance.Log.LogInfo($"Modded runs: {Path.GetFileName(path)} is tagged modded ({(mods.Count == 0 ? "no mod running now, the run was modded before" : string.Join(", ", mods))})");
        }
        catch (Exception e)
        {
            if (_hasLoggedSaveFailure) return;
            _hasLoggedSaveFailure = true;
            Plugin.Instance.Log.LogError($"Modded runs: tagging a save failed, it shows as plain: {e}");
        }
    }

    private static void ListPostfix(Il2CppSystem.Collections.Generic.List<SaveSlots.GameEntry> __result)
    {
        try
        {
            if (__result == null) return;
            for (var g = 0; g < __result.Count; g++)
            {
                var saves = __result[g]?.saves;
                if (saves == null) continue;
                var runPaths = new List<string>();
                for (var s = 0; s < saves.Count; s++)
                {
                    var path = saves[s]?.path;
                    if (!string.IsNullOrEmpty(path)) runPaths.Add(path);
                }
                for (var s = 0; s < saves.Count; s++)
                {
                    var entry = saves[s];
                    if (entry?.summary == null || string.IsNullOrEmpty(entry.path)) continue;
                    var ids = ModdedRuns.LabelIds(entry.path, runPaths);
                    if (ids == null) continue;
                    entry.summary.company = ModdedLabel.Apply(entry.summary.company, NamesOf(ids));
                }
            }
        }
        catch (Exception e)
        {
            if (_hasLoggedListFailure) return;
            _hasLoggedListFailure = true;
            Plugin.Instance.Log.LogError($"Modded runs: labelling the load list failed, it shows without the tag: {e}");
        }
    }

    private static List<string> NamesOf(IReadOnlyList<string> ids)
    {
        var registry = Plugin.Instance.Registry;
        return ids.Select(id => registry.Mods.FirstOrDefault(m => m.Info.Id == id)?.Info.Name ?? id).ToList();
    }

    private static void DeletePostfix(string path)
    {
        try
        {
            if (ModdedRuns.Remove(path) > 0) Plugin.Instance.Log.LogInfo($"Modded runs: removed the modded tag of the deleted {Path.GetFileName(path)}");
        }
        catch (Exception e)
        {
            if (_hasLoggedDeleteFailure) return;
            _hasLoggedDeleteFailure = true;
            Plugin.Instance.Log.LogError($"Modded runs: removing a modded tag file after a delete failed, an orphan .mods file stays next to the saves: {e}");
        }
    }
}

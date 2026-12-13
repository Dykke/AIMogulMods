using System;
using AITycoon.Core;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class RemovalPatches
{
    private static bool _hasLoggedSaveFailure;
    private static bool _hasLoggedLoadFailure;

    public static void Apply(Harmony harmony)
    {
        Patch(harmony, nameof(SaveStore.Save), nameof(SavePostfix));
        Patch(harmony, nameof(SaveStore.Load), nameof(LoadPostfix));
    }

    private static void Patch(Harmony harmony, string method, string postfix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(typeof(SaveStore), method);
            if (original == null)
            {
                log.LogWarning($"Mod removal: SaveStore.{method} not found, mods cannot be removed from a game");
                return;
            }
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(RemovalPatches), postfix) { priority = Priority.Last });
            log.LogInfo($"Mod removal: patched SaveStore.{method}");
        }
        catch (Exception e)
        {
            log.LogError($"Mod removal: patching SaveStore.{method} failed, mods cannot be removed from a game: {e}");
        }
    }

    private static void SavePostfix(string path)
    {
        try
        {
            RemovalRuntime.Saved(path);
        }
        catch (Exception e)
        {
            if (_hasLoggedSaveFailure) return;
            _hasLoggedSaveFailure = true;
            Plugin.Instance.Log.LogError($"Mod removal: handling SaveStore.Save failed, later failures are not logged: {e}");
        }
    }

    private static void LoadPostfix(string path, Simulation __result)
    {
        try
        {
            if (__result != null) RemovalRuntime.Loaded(path, __result);
        }
        catch (Exception e)
        {
            if (_hasLoggedLoadFailure) return;
            _hasLoggedLoadFailure = true;
            Plugin.Instance.Log.LogError($"Mod removal: handling SaveStore.Load failed, later failures are not logged: {e}");
        }
    }
}

using System;
using AITycoon.Core;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class SaveDataPatches
{
    private static bool _hasLoggedSaveFailure;
    private static bool _hasLoggedPrepareFailure;
    private static bool _hasLoggedLoadFailure;
    private static bool _hasLoggedDeleteFailure;
    private static bool _hasLoggedNewGameFailure;

    public static void Apply(Harmony harmony)
    {
        Patch(harmony, typeof(SaveStore), nameof(SaveStore.Save), nameof(SavePostfix));
        Patch(harmony, typeof(SaveStore), nameof(SaveStore.Prepare), nameof(PreparePostfix));
        Patch(harmony, typeof(SaveStore), nameof(SaveStore.Load), nameof(LoadPostfix));
        Patch(harmony, typeof(SaveSlots), nameof(SaveSlots.Delete), nameof(DeletePostfix));
        Patch(harmony, typeof(Simulation), nameof(Simulation.NewGame), nameof(NewGamePostfix));
    }

    private static void Patch(Harmony harmony, Type target, string method, string postfix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(target, method);
            if (original == null)
            {
                log.LogWarning($"Mod kit: {target.Name}.{method} not found, mods cannot keep data with the save");
                return;
            }
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(SaveDataPatches), postfix));
            log.LogInfo($"Mod kit: patched {target.Name}.{method}");
        }
        catch (Exception e)
        {
            log.LogError($"Mod kit: patching {target.Name}.{method} failed, mods cannot keep data with the save: {e}");
        }
    }

    private static void SavePostfix(string path, Simulation sim)
    {
        try
        {
            ModSave.Save("save", path, sim);
        }
        catch (Exception e)
        {
            if (_hasLoggedSaveFailure) return;
            _hasLoggedSaveFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: writing mod data after SaveStore.Save failed, later failures of it are not logged: {e}");
        }
    }

    private static void PreparePostfix(string path, Simulation sim)
    {
        try
        {
            ModSave.Save("autosave", path, sim);
        }
        catch (Exception e)
        {
            if (_hasLoggedPrepareFailure) return;
            _hasLoggedPrepareFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: writing mod data after SaveStore.Prepare failed, later failures of it are not logged: {e}");
        }
    }

    private static void LoadPostfix(string path, Simulation __result)
    {
        try
        {
            if (__result == null) return;
            var dropped = GameActions.Clear();
            if (dropped > 0) Plugin.Instance.Log.LogInfo($"Mod kit: {dropped} queued game action(s) dropped, another game was loaded");
            GameClock.Reset();
            ModSave.Load(path, __result);
        }
        catch (Exception e)
        {
            if (_hasLoggedLoadFailure) return;
            _hasLoggedLoadFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: reading mod data after SaveStore.Load failed, later failures of it are not logged: {e}");
        }
    }

    private static void NewGamePostfix(Simulation __result)
    {
        try
        {
            if (__result == null) return;
            ModSave.NewGame(__result);
        }
        catch (Exception e)
        {
            if (_hasLoggedNewGameFailure) return;
            _hasLoggedNewGameFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: resetting mod data for a new game failed, later failures of it are not logged: {e}");
        }
    }

    private static void DeletePostfix(string path)
    {
        try
        {
            ModSave.Delete(path);
        }
        catch (Exception e)
        {
            if (_hasLoggedDeleteFailure) return;
            _hasLoggedDeleteFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: removing mod data after SaveSlots.Delete failed, later failures of it are not logged: {e}");
        }
    }
}

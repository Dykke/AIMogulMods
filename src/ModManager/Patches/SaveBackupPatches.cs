using System;
using AITycoon.Core;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class SaveBackupPatches
{
    public static void Apply(Harmony harmony)
    {
        Patch(harmony, nameof(SaveStore.Load), nameof(LoadPrefix), true, Priority.First);
        Patch(harmony, nameof(SaveStore.Prepare), nameof(PreparePrefix), true, Priority.First);
        Patch(harmony, nameof(SaveStore.Save), nameof(SavePostfix), false, Priority.Last);
    }

    private static void Patch(Harmony harmony, string method, string patch, bool isBefore, int priority)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(typeof(SaveStore), method);
            if (original == null)
            {
                log.LogWarning($"Save backup: SaveStore.{method} not found, some copies are not made");
                return;
            }
            var hook = new HarmonyMethod(typeof(SaveBackupPatches), patch) { priority = priority };
            if (isBefore) harmony.Patch(original, prefix: hook);
            else harmony.Patch(original, postfix: hook);
            log.LogInfo($"Save backup: patched SaveStore.{method}");
        }
        catch (Exception e)
        {
            log.LogError($"Save backup: patching SaveStore.{method} failed, some copies are not made: {e}");
        }
    }

    private static void LoadPrefix(string path) => SaveBackupRuntime.Loading(path);

    private static void PreparePrefix(string path) => SaveBackupRuntime.Saved(path);

    private static void SavePostfix(string path) => SaveBackupRuntime.Saved(path);
}

using System;
using AITycoon.Runtime;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class SessionPatches
{
    private static bool _hasLoggedFailure;

    public static void Apply(Harmony harmony)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(typeof(GameBootstrap), "BeginSession");
            if (original == null)
            {
                log.LogWarning("Mod kit: GameBootstrap.BeginSession not found, a change queued in one game can land in the next one");
                return;
            }
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(SessionPatches), nameof(Postfix)));
            log.LogInfo("Mod kit: patched GameBootstrap.BeginSession");
        }
        catch (Exception e)
        {
            log.LogError($"Mod kit: patching GameBootstrap.BeginSession failed, a change queued in one game can land in the next one: {e}");
        }
    }

    private static void Postfix()
    {
        try
        {
            var dropped = GameActions.Clear();
            GameClock.Reset();
            Plugin.Instance.Log.LogInfo($"Mod kit: a new game session starts, the clock gate is reset{(dropped > 0 ? $", {dropped} queued game action(s) dropped" : "")}");
        }
        catch (Exception e)
        {
            if (_hasLoggedFailure) return;
            _hasLoggedFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: resetting for a new game session failed, later failures of it are not logged: {e}");
        }
    }
}

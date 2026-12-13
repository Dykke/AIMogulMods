using System;
using AITycoon.Core;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class GameClockPatches
{
    private static bool _hasLoggedDailyFailure;
    private static bool _hasLoggedMonthlyFailure;

    public static void Apply(Harmony harmony)
    {
        Patch(harmony, "DailyHardware", nameof(DailyPostfix));
        Patch(harmony, "MonthlyVendors", nameof(MonthlyPostfix));
    }

    private static void Patch(Harmony harmony, string method, string postfix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(typeof(Simulation), method);
            if (original == null)
            {
                log.LogWarning($"Mod kit: Simulation.{method} not found, mods get no {(method == "DailyHardware" ? "daily" : "monthly")} calls");
                return;
            }
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(GameClockPatches), postfix));
            log.LogInfo($"Mod kit: patched Simulation.{method}");
        }
        catch (Exception e)
        {
            log.LogError($"Mod kit: patching Simulation.{method} failed, mods get no calls from it: {e}");
        }
    }

    private static void DailyPostfix(Simulation __instance)
    {
        try
        {
            GameClock.RaiseDaily(__instance);
        }
        catch (Exception e)
        {
            if (_hasLoggedDailyFailure) return;
            _hasLoggedDailyFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: the daily tick failed, later failures of it are not logged: {e}");
        }
    }

    private static void MonthlyPostfix(Simulation __instance)
    {
        try
        {
            GameClock.RaiseMonthly(__instance);
        }
        catch (Exception e)
        {
            if (_hasLoggedMonthlyFailure) return;
            _hasLoggedMonthlyFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: the monthly tick failed, later failures of it are not logged: {e}");
        }
    }
}

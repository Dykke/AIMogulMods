using System;
using AIMogulMods.ModManager.Core;
using AITycoon.Runtime;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class SteamServicePatch
{
    private static bool _hasLoggedBlock;
    private static bool _hasLoggedFailure;

    public static void Apply(Harmony harmony)
    {
        Patch(harmony, nameof(SteamService.Unlock), nameof(BlockPrefix));
        Patch(harmony, nameof(SteamService.Mark), nameof(BlockPrefix));
        Patch(harmony, nameof(SteamService.Sync), nameof(BlockPrefix));
        Patch(harmony, nameof(SteamService.Add), nameof(AddPrefix));
    }

    private static void Patch(Harmony harmony, string target, string prefix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(typeof(SteamService), target);
            if (original == null)
            {
                log.LogWarning($"Achievement block: SteamService.{target} not found, it is not blocked");
                return;
            }
            harmony.Patch(original, prefix: new HarmonyMethod(typeof(SteamServicePatch), prefix));
        }
        catch (Exception e)
        {
            log.LogError($"Achievement block: patching SteamService.{target} failed, it is not blocked: {e}");
        }
    }

    private static bool BlockPrefix() => !ShouldBlock();

    private static bool AddPrefix(ref bool __result)
    {
        if (!ShouldBlock()) return true;
        __result = false;
        return false;
    }

    private static bool ShouldBlock()
    {
        try
        {
            var owner = Plugin.Instance;
            if (!AchievementPolicy.ShouldBlock(owner.Settings.BlockAchievements, owner.Registry.IsAnyEnabled, LoadedPlugins.Unmanaged().Count)) return false;
            if (!_hasLoggedBlock)
            {
                _hasLoggedBlock = true;
                owner.Log.LogInfo("Steam achievements and stats are blocked this session: mods are on and the block switch is on");
            }
            return true;
        }
        catch (Exception e)
        {
            if (!_hasLoggedFailure)
            {
                _hasLoggedFailure = true;
                Plugin.Instance.Log.LogError($"Achievement block check failed, Steam calls go through: {e}");
            }
            return false;
        }
    }
}

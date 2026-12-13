using System;
using AITycoon.Core;
using AITycoon.Runtime;
using HarmonyLib;

namespace AIMogulMods.ModManager.Patches;

internal static class ResearchPatches
{
    private static bool _hasLoggedDataFailure;
    private static bool _hasLoggedRivalFailure;
    private static bool _hasLoggedAutoFailure;
    private static bool _hasLoggedHeadingFailure;

    public static void Apply(Harmony harmony)
    {
        Patch(harmony, typeof(GameBootstrap), "LoadData", null, new HarmonyMethod(typeof(ResearchPatches), nameof(LoadDataPostfix)) { priority = Priority.Last });
        Patch(harmony, typeof(Simulation), "AiIgnores", null, new HarmonyMethod(typeof(ResearchPatches), nameof(AiIgnoresPostfix)));
        Patch(harmony, typeof(Simulation), "AutoPickResearch", new HarmonyMethod(typeof(ResearchPatches), nameof(AutoPickResearchPrefix)), null);
        Patch(harmony, typeof(TechnologyGraph), "LayoutNodes", null, new HarmonyMethod(typeof(ResearchPatches), nameof(LayoutNodesPostfix)));
    }

    private static void Patch(Harmony harmony, Type target, string method, HarmonyMethod? prefix, HarmonyMethod? postfix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(target, method);
            if (original == null)
            {
                log.LogWarning($"Mod kit: {target.Name}.{method} not found, mod research may not work");
                return;
            }
            harmony.Patch(original, prefix, postfix);
            log.LogInfo($"Mod kit: patched {target.Name}.{method}");
        }
        catch (Exception e)
        {
            log.LogError($"Mod kit: patching {target.Name}.{method} failed, mod research may not work: {e}");
        }
    }

    private static void LoadDataPostfix(GameData __result)
    {
        try
        {
            ResearchWriter.AddTo(__result);
        }
        catch (Exception e)
        {
            if (_hasLoggedDataFailure) return;
            _hasLoggedDataFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: adding mod research failed, a save with it may not load: {e}");
        }
    }

    private static void AiIgnoresPostfix(TechDef t, ref bool __result)
    {
        try
        {
            if (ResearchWriter.Blocked(false).Count > 0 && ResearchWriter.IsBlocked(t.id, false)) __result = true;
        }
        catch (Exception e)
        {
            if (_hasLoggedRivalFailure) return;
            _hasLoggedRivalFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: keeping rivals off mod research failed, later failures of it are not logged: {e}");
        }
    }

    private static void AutoPickResearchPrefix(Simulation __instance, Company c, ref Il2CppSystem.Collections.Generic.HashSet<string> skipped)
    {
        try
        {
            var blocked = ResearchWriter.Blocked(c.id == __instance.Player.id);
            if (blocked.Count == 0) return;
            skipped ??= new Il2CppSystem.Collections.Generic.HashSet<string>();
            foreach (var id in blocked) skipped.Add(id);
        }
        catch (Exception e)
        {
            if (_hasLoggedAutoFailure) return;
            _hasLoggedAutoFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: keeping auto research off mod research failed, later failures of it are not logged: {e}");
        }
    }

    private static void LayoutNodesPostfix(TechnologyGraph __instance)
    {
        try
        {
            ResearchHeadings.Draw(__instance);
        }
        catch (Exception e)
        {
            if (_hasLoggedHeadingFailure) return;
            _hasLoggedHeadingFailure = true;
            Plugin.Instance.Log.LogError($"Mod kit: drawing the research headings failed, later failures of it are not logged: {e}");
        }
    }
}

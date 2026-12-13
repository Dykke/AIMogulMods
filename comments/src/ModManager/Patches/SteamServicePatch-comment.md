# SteamServicePatch.cs comments
Source: src/ModManager/Patches/SteamServicePatch.cs

## L13 `public static void Apply(Harmony harmony)`
`SteamService` (AITycoon.Runtime, static) is the game's only route to Steam achievements and stats: `Unlock` and `Sync` for achievements, `Add` and `Mark` for stats. Each is patched on its own so one failed hook is logged and the others still apply.

## L21 `private static void Patch(Harmony harmony, string target, string prefix)`
A failed patch leaves that call unblocked and says so in the console, instead of stopping the plugin from loading.

## L42 `private static bool AddPrefix(ref bool __result)`
`Add` returns whether the stat was added; when blocked it reports `false` to the game, as if Steam were not active.

## L49 `private static bool ShouldBlock()`
Fails open: if the check itself throws, the Steam call goes through. The block is off by default and only exists so a player can keep mod runs out of their Steam record, so a broken check should never cost a real achievement. Logged once per session. A BepInEx plugin that did not register with the manager counts as a mod here, with the block switch on, because it can change the run and the manager cannot switch it off.

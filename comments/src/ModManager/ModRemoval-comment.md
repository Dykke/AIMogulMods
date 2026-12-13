# ModRemoval.cs comments
Source: src/ModManager/ModRemoval.cs

## L14 `public static void Register(string modId, IReadOnlyList<string> researchIds, Action<Simulation>? cleanup)`
For a mod with data the manager cannot see: research it adds itself (not through the kit) and state of its own. The cleanup runs in the load postfix on the game's loading thread, so it must only change game state and the mod's own fields, never the UI. Register in `Load`, so a switched off mod can still be removed. Guide: docs/modding/02-manager-api.md.

# PatchList.cs comments
Source: src/ModManager/PatchList.cs

## L13 `private static string _lastSummary = "";`
The Manage tab is rebuilt on every refresh, so the summary is logged only when it changes; otherwise the console would fill with the same line.

## L38 `names[Plugin.Guid] = Plugin.Name;`
Set last so the manager's own name wins over anything a plugin claims for its GUID. Mods registered with the manager win over their BepInEx plugin name, since their `Info.Name` is the one the player sees in the list above.

## L15-L30 `public static IReadOnlyList<PatchedMethod>? Read()`
`Harmony.GetAllPatchedMethods` on IL2CPP (HarmonyX) is not yet tried in the game (Mod Kit Phase 5 asks for that spike first). If it throws, the tab says the list could not be read and the reason is logged once, so nothing else in the tab breaks.

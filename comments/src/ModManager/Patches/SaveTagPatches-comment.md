# SaveTagPatches.cs comments
Source: src/ModManager/Patches/SaveTagPatches.cs

## L19 `public static void Apply(Harmony harmony)`
The label is put on the `SaveSummary.company` of each entry that `SaveSlots.List` returns, in memory only. Nothing is written to the game's own `.summary.json`, so removing the manager leaves every game file as the game made it. `SaveSlots.List` is a public static method, a safer target than the private `TycoonUI.GameTitle`, which the compiler may have inlined. Seen in game 2026-12-08: the label shows in the Load game list and on the main menu's Load game card, so `GameTitle` and `SaveLine` need no patch.

## L67 `private static void LoadPrefix(string path)`
A prefix, not a postfix, so the check also runs when the load fails: a save that needs a mod the player switched off ends in the game's error 4-4256, and that is when the hint matters most. The warning is a game toast (`TycoonUI.Notify`) shown two seconds later by `LoadWarning`, so it does not collide with the game's own loading screen or error window.

## L83 `private static void SavePostfix(string path)`
Runs after every `SaveStore.Save`, autosaves included, so a run is tagged by the first save made with a mod on. The log line appears only when the tag file is new, so autosaves do not repeat it. Plugins that did not register with the manager (`LoadedPlugins.Unmanaged`) are written into the tag too, as `guid version`, so a run played with another modder's plugin is tagged modded even when no managed mod is on. The load check (`LoadPrefix`) adds the same plugins to the running ids, so a plugin that is loaded is never reported missing.

## L100 `private static void ListPostfix(Il2CppSystem.Collections.Generic.List<SaveSlots.GameEntry> __result)`
Each run (`GameEntry`) is labelled as a whole through `ModdedRuns.LabelIds`, because the game builds the run's title from its newest save, and a save without a tag file must not hide the label. The tag files are read each time the list is built, which is one small file per save.

## L133 `private static List<string> NamesOf(IReadOnlyList<string> ids)`
Shows the display name of each mod; a mod that is no longer installed shows its id.

## L139 `private static void DeletePostfix(string path)`
`SaveSlots.Delete(path)` removes the save, its `.bak`, `.summary.json` and `.damaged_*` but not a file it does not know, so the tag file is removed here.

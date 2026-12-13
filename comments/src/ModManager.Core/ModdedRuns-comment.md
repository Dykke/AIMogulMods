# ModdedRuns.cs comments
Source: src/ModManager.Core/ModdedRuns.cs

## L11 `public const string Extension = ".mods";`
The tag is a file next to each save, `<save>.json.mods`, the same way the GPU fab keeps `<save>.json.gpufab`. A file with that suffix survived the game's v1.0.10 `CleanLeftovers`. The game's own `DeleteGame` removes `<gameId>__*`, so it takes these files with it; a single `Delete(path)` does not, so the plugin removes the one file itself.

## L23 `public static string GameIdOf(string savePath)`
The game names a save `<gameId>__auto.json` or `<gameId>__manual_<stamp>.json`, and a game id holds single underscores only, so the id is everything before the first double underscore.

## L32 `public static bool Write(string savePath, IReadOnlyList<string> runningMods, DateTime now)`
A run is modded once any mod is running at a save (the user's rule, 2026-12-08), and it stays modded: a save with every mod switched off still gets a tag when an earlier save of the same run has one. The list in the file is what ran at that save, for the player to read; the tag itself is the file's existence.

## L56 `public static IReadOnlyList<string> ModIdsOf(string savePath) => ModsOf(savePath).Select(IdOf).ToList();`
The tag file stores `id version`; the id is the part before the first space, because a mod id has no spaces.

## L58 `public static IReadOnlyList<string>? LabelIds(string savePath, IReadOnlyList<string> runSavePaths)`
The Load list labels a run from its newest save, so the label is decided per run, not per file: a save with no tag file (a hand copied save, a restored backup, a save made by an older build) still shows the label when another save of its run has one, and takes the mod names of the newest tagged save. A tagged save keeps its own names. Null means the run was never saved with a mod. Found 2026-12-08 when a throwaway copy of a save, newest by its `savedAt`, hid the label of a modded run.

## L68 `public static IReadOnlyList<string> MissingMods(string savePath, IReadOnlyCollection<string> runningIds) =>`
The mods a save was made with that are not running now, by id. An unreadable or missing tag file gives an empty list: a warning that cannot be trusted is worse than none. The tag file keeps the mods of the last save of that file, so a run saved once with every mod off lists none and does not warn.

## L85 `private static bool RunHasSidecar(string savePath)`
Looks at the other saves of the run in the same folder, not a memory of the session, so the answer is the same after a restart.

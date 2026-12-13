# SaveBackups.cs comments
Source: src/ModManager.Core/SaveBackups.cs

## L12 `internal sealed class SaveBackups`
A copy of each save before mods first write to it, then rolling copies. The limits are the constants in this file.

## L25 `private static readonly Regex SaveShape`
The names the game gives saves: `__auto`, `__manual_<stamp>` and `_2` for a second one in the same second. `__recovery.json.recovery` and summaries are not saves.

## L92 `public bool BackUpBeforeRemoval(string savePath, string modName)`
The copy made before a safe mod removal. It is made whatever the "Back up saves" setting says and even when a rolling copy already holds the same file, and neither the rolling trim nor the 20 minute rule counts it, so it is never rotated out: a removal must never cost the player the save they had.

## L103 `public bool BackUpIfDue(string savePath)`
Copies the newest save on disk, not `savePath`: before an autosave the named file is still the previous one or not there yet.

## L173 `private static bool IsModData(string path)`
Any `<save>.json.<ext>` that is not the game's own counts as a mod's data, so a mod the manager has never heard of is still noticed and copied.

## L210 `source.Refresh();`
The game writes saves on its own thread. A copy of a file that changed underneath is thrown away.

## L243 `private static void CopyShared(string from, string to)`
`File.Copy` holds the source in a way that would make the game's own save fail while it replaces the file. This lets the game write, rename and delete it.

## L270 `private void Stamp(string summaryPath)`
Only the two fields are replaced, so the rest stays as the game wrote it. The new `savedAt` puts the restored save at the top of the Load list.

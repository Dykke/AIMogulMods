# SaveBackupPatches.cs comments
Source: src/ModManager/Patches/SaveBackupPatches.cs

## L12 `Patch(harmony, nameof(SaveStore.Prepare), nameof(PreparePrefix), true, Priority.First);`
Autosaves go through `Prepare`, not `Save`. Mods write their data files in their own patches on it, so this runs first, while the files on disk still belong to the previous save.

## L13 `Patch(harmony, nameof(SaveStore.Save), nameof(SavePostfix), false, Priority.Last);`
Last, so the manager's tag and every mod's data file are already written beside the new save.

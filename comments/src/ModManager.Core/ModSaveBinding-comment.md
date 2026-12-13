# ModSaveBinding.cs comments
Source: src/ModManager.Core/ModSaveBinding.cs

## L23 `public void Save(string savePath, TContext context)`
Data from the mod is written, nothing from the mod means the file is removed, so a save does not keep stale data the mod no longer has. A file that was blocked when it was read is never written over; that is logged as a warning for the mod.

## L30 `public void Load(string savePath, TContext context)`
`apply` is called for every load, with null when there is nothing usable, so a mod can reset what it kept from the game it had open before.

## L37 `public void Reset(TContext context) => _apply(context, null);`
A new game has no file to read, and null is what `apply` already treats as start fresh.

## L39 `public void Remove(string savePath)`
Removes the file, its temp file and its set aside copies, the same set `ModSaveFile.Remove` knows, and nothing that belongs to another mod.

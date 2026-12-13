# KnownSuffixes.cs comments
Source: src/ModManager.Core/KnownSuffixes.cs

## L8 `internal sealed class KnownSuffixes`
The suffixes mods have claimed, kept across sessions in the manager's data folder. A save deleted in a session where a mod did not run (switched off, or removed) would otherwise leave that mod's file behind for good, because the claim only exists while the mod registers.

## L25 `_path = Path.Combine(folder, "save-suffixes");`
The file is `save-suffixes.known`, not `save-suffixes.json`: it is a `ModSaveFile`, which refuses `.json` as a suffix because that is the game's own, and it gets the size limit, atomic write and damage handling from it.

## L12 `public const long MaxBytes = 64 * 1024;`
A hostile or runaway file is never read whole. Over the limit it is treated as damaged: set aside as `.bad-`, a warning is logged and the list starts empty.

## L14 `public const int MaxCount = 200;`
The file cannot grow without bound, and a file claiming more is refused whole. No real set of mods comes near it.

## L32 `if (SaveSuffix.IsAllowed(suffix)) _suffixes.Add(suffix);`
A line of the file that is not a legal suffix is skipped and the valid ones are kept, so a hand edit cannot make the delete reach a file of the game.

## L41 `public bool Add(string suffix)`
Throws for a suffix that is not allowed or past the count, which only a mod bug can cause. A file that cannot be written (blocked by another program) is a warning and the suffix is kept for this session, so the delete still works for mods that ran.

## L58 `public int RemoveFor(string savePath) => Suffixes.Sum(suffix => SaveSuffix.RemoveFiles(savePath, suffix));`
Called when the game deletes a save. Returns how many files went, so the log can say it.

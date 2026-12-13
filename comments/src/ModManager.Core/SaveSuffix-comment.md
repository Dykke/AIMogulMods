# SaveSuffix.cs comments
Source: src/ModManager.Core/SaveSuffix.cs

## L16 `public static bool IsAllowed(string? suffix) =>`
One rule for what may be added to a save's file name, shared by `ModSaveFile` and the list of known suffixes. A suffix that could name a game file (`.bak`, `.tmp`, `.json`, the game's `.damaged` copies) or climb out of the folder is refused, so a mod cannot make the manager write over or delete a file of the game.

## L19 `public static int RemoveFiles(string savePath, string suffix)`
Removes only the exact name `<save><suffix>`, its `.tmp` and its `.bad-` copies. A longer suffix that starts the same (`.hellomod2` next to `.hellomod`) and any other save's files are left alone, which is why the match is on the whole name and not on a prefix.

# LoadWarning.cs comments
Source: src/ModManager/Ui/LoadWarning.cs

## L31 `public static void OnFrame()`
The toast waits two seconds so the game has finished switching screens, and is dropped after 30 s if the game UI never appears. It is a toast and not a manager window: the game tracks one open modal, and a second one over its error window froze the game in an earlier test. Not yet seen in game: if `Notify` shows nothing on the main menu, the message still sits in the log and the console.

## L20 `var shown = missingIds.Where(id => !RemovalRuntime.IsRemoving(id)).ToList();`
A safe mod removal reloads the save after switching the mod off, and that save's tag still names the mod. Without this the player would be told to switch the mod back on right after removing it (seen in auto test run 20261213_075530). The new save is tagged without the mod, so later loads do not warn either.

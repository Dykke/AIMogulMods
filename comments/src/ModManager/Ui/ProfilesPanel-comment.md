# ProfilesPanel.cs comments
Source: src/ModManager/Ui/ProfilesPanel.cs

## L48 `ui.Text(pasteRow, _status.Length > 0 ? _status : " ", ...);`
The status line is always there, with a space when empty, so a message appearing does not push the rows below it down (a control keeps its place when its state changes).

## L96 `private static void Paste()`
Paste only adds a profile, it never applies one. The user loads it on purpose, so pasted text from someone else never changes settings by itself. Values for mods or settings that are not installed are dropped by `ProfileStore.Import` and counted in the message.

## L119 `private static Il2CppSystem.Action Act(string operation, Action action) => GameUi.Act(() =>`
Each button catches its own errors: the click runs inside a game UI event, and an exception there must not reach the game. The error goes to the console and to the status line.

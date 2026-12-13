# ConsoleWindow.cs comments
Source: src/ModManager/Ui/ConsoleWindow.cs

## L20 `Plugin.Instance.Lines.Added += _ => _isDirty = true;`
Log lines can arrive on any thread, so the handler only sets a flag and the window renders on the main thread in `ManagerHost.Frame`.

## L68 `StytemCopyBuffer.systemCopyBuffer = string.Join("\n", Plugin.Instance.Lines.Lines.Select(Format));`
`GUIUtility.systemCopyBuffer` is stripped from this game build. The engine's internal `StytemCopyBuffer` (Unity's own spelling) is kept and does the same.

## L33 `GameUi.CloseModal(_overlay);`
Closes through the game's `CloseOverlay`; see the GameUi comment file.

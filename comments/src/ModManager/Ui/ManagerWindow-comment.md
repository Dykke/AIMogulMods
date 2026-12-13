# ManagerWindow.cs comments
Source: src/ModManager/Ui/ManagerWindow.cs

## L53 `var log = Plugin.Instance.Log;`
Three log lines around the modal and the render, added 2026-12-08 after the game froze for 15 s right after the Numpad 2 hotkey line with nothing logged after it. The last line seen in the log says how far the open got, so the next freeze names the step (the game making the modal, or our render).

## L55 `_body = ui.Modal(Title);`
The window is the game's own `TycoonUI.Modal`, the same one the Handbook and Activity log use, so its look and every control state come from the game. The overlay is found by walking up, because closing with the game's close button removes it and `IsOpen` checks whether it is still in a panel.

## L83-L87 `var button = ui.Button(tabs, label, GameUi.Act(() =>`
A tab click only marks the window dirty. Rendering inside the click would clear the button that is still handling its own event, so the render runs on the next frame through `ManagerHost.Frame`.

## L62-L67 `private static void Close()`
Closes through `GameUi.CloseModal`, so the game's `CloseOverlay` runs. See the GameUi comment file.

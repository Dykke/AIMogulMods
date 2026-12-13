# ModWindow.cs comments
Source: src/ModManager/Kit/ModWindow.cs

## L13 `private const float RefreshSeconds = 1f;`
Once a second is enough for facts and tables and cheap for the game. It runs on unscaled time, so a paused game still refreshes the window.

## L59 `_overlay = GameUi.FindUp(_body, "overlay") ?? _body;`
`TycoonUI.Modal` returns the body; the overlay above it is what the game tracks as the open modal and what must be closed.

## L70 `public void Close()`
Closes through `GameUi.CloseModal`, never by removing the element: the game keeps the open modal, its live updates and the paused speed, and a window removed by hand froze the game (see `GameUi`).

## L99 `private void OnFrame()`
Subscribed to `ManagerHost.Frame` only while the window is open, and unsubscribed when the game closes it by its own button or Escape (the overlay is then no longer shown). Everything is caught here: an exception thrown in a `Frame` handler would stop the handlers after it for that frame.

## L116 `if (Time.unscaledTime < _nextRefresh) return;`
A rebuild asked for (`Rebuild`, a page tab) wins over the timed refresh. The tab buttons only set a flag: the rebuild runs on the next frame, because clearing the window inside the click of one of its own buttons is not safe.

## L140 `ui.Text(content, "This page could not be built. The Mod Manager console has the reason.", "small warn");`
A page that throws leaves a visible line in place of its content and one error in the console, so a bug in a mod's page never reaches the game.

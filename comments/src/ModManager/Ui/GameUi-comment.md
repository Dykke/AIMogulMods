# GameUi.cs comments
Source: src/ModManager/Ui/GameUi.cs

## L24-L30 `public static void CloseModal(VisualElement? overlay)`
A `TycoonUI.Modal` window must be closed through the game's own `CloseOverlay`, as its close button and Escape do. `Modal` pauses the game and records the open overlay, a pulse action and the start of its live-update callbacks; `CloseOverlay` clears all of that and restores the speed. Removing the overlay by hand left that state stale, and the game froze on the next close (2026-12-07, Numpad 0 on the open configs tab). Only one game modal is open at a time (`Modal` closes the previous one first), so a shown overlay is always the game's current one. The plain removal is kept for the moment before the game UI is found.

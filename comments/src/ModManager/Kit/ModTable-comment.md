# ModTable.cs comments
Source: src/ModManager/Kit/ModTable.cs

## L20 `var box = new VisualElement();`
A plain element, never the game's `.column` class: that class is a multi-column layout piece and squeezes the rows (seen 2026-12-06). The header and the rows are the game's own `thead` and `TRow`, so the table reads like the game's own tables.

## L28 `public Label[] AddRow(Action? onClick, params string[] texts)`
Returns the cell labels so a refresh can change a number in place. A row with too few texts gets empty cells, one with too many drops the extra, so a mistake in a mod never throws inside the game's UI code. A number column uses the game's `mono` class.

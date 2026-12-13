# ModFields.cs comments
Source: src/ModManager/Kit/ModFields.cs

## L15 `public static VisualElement FieldRow(TycoonUI ui, VisualElement parent)`
A row of fields that line up on the bottom edge, as the fab and app windows have them: a field's label sits above its box, so the boxes are aligned, not the labels.

## L22 `public static void Share(VisualElement element)`
A game `field` is only as wide as its label, so boxes in a row would be unequal. Equal `flex-grow` with a zero basis gives every box the same share (`FabUi.Share` did the same).

## L36 `public static VisualElement Switch(TycoonUI ui, VisualElement parent, string label, bool isOn, Action<bool> changed)`
The game's own switch, with its label on the left taking the free width. The handler goes through `GameUi.Act`, the only safe way to hand a delegate to the game, and is guarded: an exception in a mod's handler is logged once and never reaches the game's UI code.

## L60 `public static GroupedDoubleField NumberBox(VisualElement row, string label, NumberRule rule, double value, Action<double> changed)`
The game's grouped number field, the one the Mod Manager uses for number settings. `isDelayed` makes it apply on Enter or when it loses focus, not on every key. The rule (in Core, with tests) clamps and rounds what was typed and the box shows the corrected value; the handler runs only when the corrected value differs from the one before. A number is a typed box, never a slider.

Only the `field` class, as the game's own `TycoonUI.Number` adds (read from the ISIL dump, 2026-12-13). The `amount-field` class the settings rows use moved the box down in a field row and cut off its bottom edge (picture `40-hello-window.png`, runs from 2026-12-11 on).

## L77 `internal static void Guard(string what, Action action)`
A handler runs from the game's UI event loop, where an exception would be unhandled. It is logged once for all kit handlers, so a handler that throws on every click does not flood the console.

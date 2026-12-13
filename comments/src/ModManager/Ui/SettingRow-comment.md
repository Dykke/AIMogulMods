# SettingRow.cs comments
Source: src/ModManager/Ui/SettingRow.cs

## L42-L53 `private static void AddNumber(VisualElement row, string id, SettingSpec spec, double value)`
Numbers use the game's own typed box: a `GroupedDoubleField` with the `amount-field` class, the same field `TycoonUI.ScaleInput` builds, but without the slider that comes with `ScaleInput` (settings are typed boxes, never sliders). `isDelayed` makes it commit on Enter or leaving the box, so a half-typed number is not applied, and the registry's normalised value (clamped and snapped to the step) is written back.

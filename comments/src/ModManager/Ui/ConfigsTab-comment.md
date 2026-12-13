# ConfigsTab.cs comments
Source: src/ModManager/Ui/ConfigsTab.cs

## L19-L33 `public static void Build(TycoonUI ui, VisualElement body)`
Typing in the search box refills only the content box under it, not the whole window, so the search field keeps focus while the results change.

## L22 `var search = ui.Input(body, "", _search);`
Built with the game's `TycoonUI.Input` and then given `tree-search`, the same two steps as the game's own technology tree search. A bare `TextField` with only `tree-search` lacked the game's `field` styling, and its empty caret sat flush left.

## L30-L31 `_content = new VisualElement();`
A plain element on purpose, with no game class. The game's `.column` class (it sits beside `.columns` and `.grid` in the game's style sheet) squeezed the rows so each control wrapped under its label. The Manage tab puts its rows straight in the body and lays out right; this container behaves the same.

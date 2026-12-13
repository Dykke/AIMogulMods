# 5. Windows and controls

Build windows from the game's own controls, so they follow its theme. No Unity default controls, no IMGUI, no colours or styles of your own.

## A window

```csharp
using AIMogulMods.ModManager.Kit;
using AIMogulMods.ModManager.Ui;

_window = new ModWindow("yourname_mymod", "My Mod", Build, Refresh);
```

```csharp
private void Build(TycoonUI ui, VisualElement body)
{
    ui.Text(body, "Facts", "h3");
    _count = ModFields.Fact(ui, body, "Count", ModFormat.Count(_data.Count));
    ui.Button(body, "Close", GameUi.Act(_window.Close), false);
}

private void Refresh() => _count.text = ModFormat.Count(_data.Count);
```

`Toggle`, `Open` and `Close` do what they say. `Refresh` runs once a second while the window is open. Call `Rebuild` when the layout itself must change. For tabs, pass a list of `ModPage(title, build, refresh)` instead.

Always close through `ModWindow` or `GameUi.CloseModal`. Removing a game window by hand (`RemoveFromHierarchy`) can freeze the game.

Delegates you give to the game need `GameUi.Act(...)`.

## Controls

| Call | What you get |
|---|---|
| `ModFields.FieldRow(ui, parent)` | A row for fields, lined up at the bottom |
| `ModFields.NumberBox(row, label, rule, value, changed)` | A typed number box. `new NumberRule(min, max, step)` |
| `ModFields.Option(row, label, names, index, changed)` | A dropdown |
| `ModFields.Switch(ui, parent, label, isOn, changed)` | A switch with its label |
| `ModFields.Fact(ui, parent, label, value)` | A label and a value |
| `ModFields.Share(element)` | Gives elements in a row equal widths |
| `new ModNote(ui, parent, text, kind)` | A note: `Normal`, `Warning` (amber), `Error` (orange). `Set` changes it |
| `ModScroll.Add(parent, maxHeight)` | A scroll list |
| `new ModTable(ui, parent, columns)` | A table. `new ModColumn(title, flex, isNumber)`, then `AddRow(onClick, texts...)` and `Clear` |
| `ModFormat.Money`, `Count`, `Days`, `Percent`, `Number` | Text in the game's style |

`ui` also has the game's own helpers: `Text`, `Box`, `Button`, `Switch`, `Modal`.

Use typed boxes for numbers, not sliders. Keep a control in its place when its state changes, so the window does not jump.

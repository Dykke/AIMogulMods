using System;
using System.Collections.Generic;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Kit;

public sealed class ModTable
{
    private readonly TycoonUI _ui;
    private readonly IReadOnlyList<ModColumn> _columns;
    private readonly VisualElement _rows;

    public ModTable(TycoonUI ui, VisualElement parent, IReadOnlyList<ModColumn> columns)
    {
        _ui = ui;
        _columns = columns;
        var box = new VisualElement();
        parent.Add(box);
        var head = ui.Box(box, "thead");
        foreach (var column in columns) ui.Cell(head, column.Title, column.Flex, "", column.IsNumber);
        _rows = new VisualElement();
        box.Add(_rows);
    }

    public Label[] AddRow(Action? onClick, params string[] texts)
    {
        var cells = ModTableRules.Cells(_columns.Count, texts);
        var row = _ui.TRow(_rows, onClick == null ? null : GameUi.Act(() => ModFields.Guard("a table row click", onClick)));
        var labels = new Label[_columns.Count];
        for (var i = 0; i < _columns.Count; i++) labels[i] = _ui.Cell(row, cells[i], _columns[i].Flex, _columns[i].IsNumber ? "mono" : "", _columns[i].IsNumber);
        return labels;
    }

    public void Clear() => _rows.Clear();
}

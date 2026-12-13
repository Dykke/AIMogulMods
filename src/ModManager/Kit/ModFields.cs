using System;
using System.Collections.Generic;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using Il2CppInterop.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Kit;

public static class ModFields
{
    private static bool _hasLoggedFailure;

    public static VisualElement FieldRow(TycoonUI ui, VisualElement parent)
    {
        var row = ui.Box(parent, "row form-row");
        row.style.alignItems = new StyleEnum<Align>(Align.FlexEnd);
        return row;
    }

    public static void Share(VisualElement element)
    {
        element.style.flexGrow = new StyleFloat(1f);
        element.style.flexBasis = new StyleLength(0f);
    }

    public static Label Fact(TycoonUI ui, VisualElement parent, string label, string value)
    {
        var row = ui.Box(parent, "row");
        var name = ui.Text(row, label, "small muted");
        name.style.width = new StyleLength(150f);
        return ui.Text(row, value, "");
    }

    public static VisualElement Switch(TycoonUI ui, VisualElement parent, string label, bool isOn, Action<bool> changed)
    {
        var row = ui.Box(parent, "row");
        var text = ui.Text(row, label, "");
        text.style.flexGrow = new StyleFloat(1f);
        return ui.Switch(row, isOn, GameUi.Act(now => Guard("a switch", () => changed(now))));
    }

    public static OptionField Option(VisualElement row, string label, IReadOnlyList<string> names, int index, Action<int> changed)
    {
        var options = new Il2CppSystem.Collections.Generic.List<string>();
        foreach (var name in names) options.Add(name);
        var field = new OptionField(label, options, Math.Max(0, index));
        field.AddToClassList("field");
        row.Add(field);
        Share(field);
        field.RegisterCallback(DelegateSupport.ConvertDelegate<EventCallback<ChangeEvent<string>>>(new Action<ChangeEvent<string>>(change =>
        {
            var at = IndexOf(names, change.newValue);
            if (at >= 0) Guard("a dropdown", () => changed(at));
        }))!);
        return field;
    }

    public static GroupedDoubleField NumberBox(VisualElement row, string label, NumberRule rule, double value, Action<double> changed)
    {
        var field = new GroupedDoubleField(label);
        field.isDelayed = true;
        field.AddToClassList("field");
        field.SetValueWithoutNotify(rule.Normalize(value, rule.Min));
        row.Add(field);
        Share(field);
        field.RegisterCallback(DelegateSupport.ConvertDelegate<EventCallback<ChangeEvent<double>>>(new Action<ChangeEvent<double>>(change =>
        {
            var applied = rule.Normalize(change.newValue, change.previousValue);
            field.SetValueWithoutNotify(applied);
            if (applied != change.previousValue) Guard("a number box", () => changed(applied));
        }))!);
        return field;
    }

    internal static void Guard(string what, Action action)
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            if (_hasLoggedFailure) return;
            _hasLoggedFailure = true;
            ManagerLog.Write(LogLevel.Error, $"Mod kit: the handler of {what} failed, later failures of handlers are not logged: {e}");
        }
    }

    private static int IndexOf(IReadOnlyList<string> names, string name)
    {
        for (var i = 0; i < names.Count; i++)
        {
            if (names[i] == name) return i;
        }
        return -1;
    }
}

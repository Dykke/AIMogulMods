using System;
using AIMogulMods.ModManager.Core;
using AITycoon.Runtime;
using Il2CppInterop.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class SettingRow
{
    public static void Add(TycoonUI ui, VisualElement parent, IManagedMod mod, SettingSpec spec)
    {
        var owner = Plugin.Instance;
        var id = mod.Info.Id;
        var row = ui.Box(parent, "row");
        var text = ui.Box(row, "column grow");
        if (spec.Kind != SettingKind.Button) ui.Text(text, spec.Label);
        if (spec.Hint.Length > 0) ui.Text(text, spec.Hint, "small muted");
        if (spec.RequiresRestart) ui.Text(text, "Needs a restart", "small warn");

        var current = owner.Settings.Get(id, spec);
        switch (spec.Kind)
        {
            case SettingKind.Number:
                AddNumber(row, id, spec, current is double number ? number : 0);
                break;
            case SettingKind.Toggle:
                ui.Switch(row, current is true, GameUi.Act(isOn => owner.Registry.Change(id, spec.Key, isOn)));
                break;
            case SettingKind.Choice:
                AddChoice(row, id, spec, current as string ?? "");
                break;
            case SettingKind.Button:
                ui.Button(row, spec.Label, GameUi.Act(() => owner.Registry.Press(id, spec.Key)), false);
                break;
        }
    }

    public static bool Matches(SettingSpec spec, string search) =>
        spec.Label.Contains(search, StringComparison.OrdinalIgnoreCase) || spec.Hint.Contains(search, StringComparison.OrdinalIgnoreCase);

    private static void AddNumber(VisualElement row, string id, SettingSpec spec, double value)
    {
        var field = new GroupedDoubleField("");
        field.isDelayed = true;
        field.AddToClassList("amount-field");
        field.SetValueWithoutNotify(value);
        row.Add(field);
        field.RegisterCallback(DelegateSupport.ConvertDelegate<EventCallback<ChangeEvent<double>>>(new Action<ChangeEvent<double>>(change =>
        {
            if (Plugin.Instance.Registry.Change(id, spec.Key, change.newValue) is double applied) field.SetValueWithoutNotify(applied);
        }))!);
    }

    private static void AddChoice(VisualElement row, string id, SettingSpec spec, string value)
    {
        var options = new Il2CppSystem.Collections.Generic.List<string>();
        foreach (var option in spec.Options) options.Add(option);
        var field = new OptionField("", options, Math.Max(0, IndexOf(spec, value)));
        row.Add(field);
        field.RegisterCallback(DelegateSupport.ConvertDelegate<EventCallback<ChangeEvent<string>>>(new Action<ChangeEvent<string>>(change =>
            Plugin.Instance.Registry.Change(id, spec.Key, change.newValue)))!);
    }

    private static int IndexOf(SettingSpec spec, string value)
    {
        for (var i = 0; i < spec.Options.Count; i++)
        {
            if (spec.Options[i] == value) return i;
        }
        return -1;
    }
}

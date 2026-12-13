using System;
using System.Linq;
using AIMogulMods.ModManager.Core;
using AITycoon.Runtime;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class ProfilesPanel
{
    private static string _name = "";
    private static string _selected = "";
    private static string _status = "";
    private static bool _isStatusProblem;

    public static void Add(TycoonUI ui, VisualElement parent)
    {
        var profiles = Plugin.Instance.Profiles;
        ui.Text(parent, "Profiles", "h3");

        var saveRow = ui.Box(parent, "row");
        var name = ui.Input(saveRow, "", _name);
        name.AddToClassList("grow");
        name.tooltip = "Profile name: letters, digits, spaces, - or _";
        name.RegisterCallback(DelegateSupport.ConvertDelegate<EventCallback<ChangeEvent<string>>>(new Action<ChangeEvent<string>>(change => _name = change.newValue ?? ""))!);
        ui.Button(saveRow, "Save", Act("save", Save), false);

        var names = profiles.Names();
        if (!names.Contains(_selected)) _selected = names.Count > 0 ? names[0] : "";
        if (names.Count > 0)
        {
            var loadRow = ui.Box(parent, "row");
            var options = new Il2CppSystem.Collections.Generic.List<string>();
            foreach (var option in names) options.Add(option);
            var picker = new OptionField("", options, Math.Max(0, names.ToList().IndexOf(_selected)));
            picker.AddToClassList("grow");
            loadRow.Add(picker);
            picker.RegisterCallback(DelegateSupport.ConvertDelegate<EventCallback<ChangeEvent<string>>>(new Action<ChangeEvent<string>>(change => _selected = change.newValue ?? ""))!);
            ui.Button(loadRow, "Load", Act("load", Load), false);
            ui.Button(loadRow, "Copy as text", Act("copy", Copy), false);
            ui.Button(loadRow, "Delete", Act("delete", Delete), false);
        }

        var pasteRow = ui.Box(parent, "row");
        ui.Button(pasteRow, "Paste as new", Act("paste", Paste), false);
        ui.Text(pasteRow, _status.Length > 0 ? _status : " ", _isStatusProblem ? "small warn grow" : "small muted grow");
    }

    private static void Save()
    {
        var name = _name.Trim();
        if (!ProfileStore.IsValidName(name))
        {
            Report($"A profile name is 1 to {ProfileStore.MaxNameLength} letters, digits, spaces, - or _", true);
            return;
        }
        var owner = Plugin.Instance;
        var isReplacing = owner.Profiles.Names().Contains(name);
        owner.Profiles.Save(name, owner.Registry.ProfileSnapshot());
        _selected = name;
        Report(isReplacing ? $"Saved \"{name}\" over the old one" : $"Saved \"{name}\"", false);
    }

    private static void Load()
    {
        var owner = Plugin.Instance;
        var values = owner.Profiles.Load(_selected);
        if (values == null)
        {
            Report($"No profile named \"{_selected}\"", true);
            return;
        }
        owner.Registry.ApplyProfile(values);
        Report($"Loaded \"{_selected}\"", false);
    }

    private static void Copy()
    {
        StytemCopyBuffer.systemCopyBuffer = Plugin.Instance.Profiles.Export(_selected);
        Report($"Copied \"{_selected}\" to the clipboard as text", false);
    }

    private static void Delete()
    {
        if (!Plugin.Instance.Profiles.Delete(_selected))
        {
            Report($"No profile named \"{_selected}\"", true);
            return;
        }
        Report($"Deleted \"{_selected}\"", false);
        _selected = "";
    }

    private static void Paste()
    {
        var owner = Plugin.Instance;
        var import = ProfileStore.Import(StytemCopyBuffer.systemCopyBuffer ?? "", owner.Registry.Mods.Select(m => m.Info).ToArray());
        if (!import.IsOk)
        {
            Report(import.Error, true);
            return;
        }
        var name = owner.Profiles.FreeName(import.SuggestedName);
        owner.Profiles.Save(name, import.Values);
        _selected = name;
        var skipped = import.SkippedEntries == 0 ? "" : $", {import.SkippedEntries} values for mods or settings not installed were left out";
        Report($"Added \"{name}\"{skipped}", false);
    }

    private static void Report(string text, bool isProblem)
    {
        _status = text;
        _isStatusProblem = isProblem;
        ManagerWindow.Refresh();
    }

    private static Il2CppSystem.Action Act(string operation, Action action) => GameUi.Act(() =>
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            Plugin.Instance.Log.LogError($"Profiles: {operation} failed: {e}");
            Report($"Could not {operation} the profile: {e.Message}", true);
        }
    });
}

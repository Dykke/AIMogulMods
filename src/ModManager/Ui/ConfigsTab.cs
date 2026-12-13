using System;
using System.Linq;
using AIMogulMods.ModManager.Core;
using AITycoon.Runtime;
using Il2CppInterop.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class ConfigsTab
{
    private const string ManagerTabId = "_manager";
    private const string BlockAchievementsLabel = "Block Steam achievements and stats while mods are on";

    private static string _sub = "";
    private static string _search = "";
    private static VisualElement? _content;

    public static void Build(TycoonUI ui, VisualElement body)
    {
        RestartBar.Add(ui, body);
        var search = ui.Input(body, "", _search);
        search.AddToClassList("tree-search");
        search.tooltip = "Search settings";
        search.RegisterCallback(DelegateSupport.ConvertDelegate<EventCallback<ChangeEvent<string>>>(new Action<ChangeEvent<string>>(change =>
        {
            _search = change.newValue ?? "";
            Fill(ui);
        }))!);
        _content = new VisualElement();
        body.Add(_content);
        Fill(ui);
    }

    private static IManagedMod[] ModsWithSettings()
    {
        var registry = Plugin.Instance.Registry;
        return registry.Mods.Where(m => registry.IsRunning(m.Info.Id) && m.Info.Settings.Count > 0).ToArray();
    }

    private static void Fill(TycoonUI ui)
    {
        if (_content == null) return;
        _content.Clear();
        var mods = ModsWithSettings();
        var search = _search.Trim();
        if (search.Length > 0)
        {
            FillSearch(ui, mods, search);
            return;
        }

        if (_sub != ManagerTabId && mods.All(m => m.Info.Id != _sub)) _sub = mods.Length > 0 ? mods[0].Info.Id : ManagerTabId;
        var tabs = ui.Box(_content, "row subnav");
        foreach (var mod in mods) AddSubTab(ui, tabs, mod.Info.Name, mod.Info.Id);
        AddSubTab(ui, tabs, Plugin.Name, ManagerTabId);

        if (_sub == ManagerTabId)
        {
            FillManager(ui, _content, "");
            return;
        }
        var chosen = mods.First(m => m.Info.Id == _sub);
        foreach (var spec in chosen.Info.Settings) SettingRow.Add(ui, _content, chosen, spec);
        ui.Button(_content, "Reset to defaults", GameUi.Act(() => Plugin.Instance.Registry.ResetMod(chosen.Info.Id)), false);
    }

    private static void FillSearch(TycoonUI ui, IManagedMod[] mods, string search)
    {
        var found = 0;
        foreach (var mod in mods)
        {
            var specs = mod.Info.Settings.Where(s => SettingRow.Matches(s, search)).ToArray();
            if (specs.Length == 0) continue;
            ui.Text(_content!, mod.Info.Name, "h3");
            foreach (var spec in specs) SettingRow.Add(ui, _content!, mod, spec);
            found += specs.Length;
        }
        found += FillManager(ui, _content!, search);
        if (found == 0) ui.Text(_content!, $"No setting matches \"{search}\".", "muted");
    }

    private static int FillManager(TycoonUI ui, VisualElement parent, string search)
    {
        var settings = Plugin.Instance.Settings;
        var hotkeys = Plugin.Instance.Hotkeys;
        var showBlock = search.Length == 0 || BlockAchievementsLabel.Contains(search, StringComparison.OrdinalIgnoreCase);
        var hotkeyIds = hotkeys.Ids.Where(id => search.Length == 0 || HotkeyRow.Matches(id, search)).ToArray();
        if (!showBlock && hotkeyIds.Length == 0) return 0;
        if (search.Length > 0) ui.Text(parent, Plugin.Name, "h3");
        else ProfilesPanel.Add(ui, parent);

        if (showBlock)
        {
            var row = ui.Box(parent, "row");
            var text = ui.Box(row, "column grow");
            ui.Text(text, BlockAchievementsLabel);
            ui.Text(text, "Off by default, so achievements stay earnable with mods.", "small muted");
            ui.Switch(row, settings.BlockAchievements, GameUi.Act(isOn =>
            {
                settings.BlockAchievements = isOn;
                settings.Save();
            }));
        }

        if (hotkeyIds.Length > 0)
        {
            ui.Text(parent, "Hotkeys", "h3");
            foreach (var id in hotkeyIds) HotkeyRow.Add(ui, parent, id);
            if (search.Length == 0) ui.Button(parent, "Reset hotkeys", GameUi.Act(HotkeyRow.ResetAll), false);
        }
        return (showBlock ? 1 : 0) + hotkeyIds.Length;
    }

    private static void AddSubTab(TycoonUI ui, VisualElement tabs, string label, string id)
    {
        var button = ui.Button(tabs, label, GameUi.Act(() =>
        {
            _sub = id;
            ManagerWindow.Refresh();
        }), false);
        if (id == _sub) button.AddToClassList("active");
    }
}

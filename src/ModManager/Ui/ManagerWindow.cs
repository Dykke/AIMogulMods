using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class ManagerWindow
{
    public const string ManageTabId = "manage";
    public const string ConfigsTabId = "configs";
    public const string BackupsTabId = "backups";

    private const string Title = "Mod Manager";

    private static VisualElement? _overlay;
    private static VisualElement? _body;
    private static string _tab = ManageTabId;
    private static bool _isDirty;

    public static bool IsOpen => GameUi.IsShown(_overlay);

    public static void Hook()
    {
        Plugin.Instance.Registry.Changed += () => _isDirty = true;
        ManagerHost.Frame += () =>
        {
            if (!_isDirty) return;
            _isDirty = false;
            if (IsOpen) Render();
        };
    }

    public static void Refresh() => _isDirty = true;

    public static void Toggle(string tabId)
    {
        if (IsOpen && _tab == tabId)
        {
            Close();
            return;
        }
        _tab = tabId;
        if (IsOpen) Render();
        else Open();
    }

    private static void Open()
    {
        var ui = ManagerHost.View;
        if (ui == null)
        {
            Plugin.Instance.Log.LogWarning("The game UI is not ready yet, try again in a moment");
            return;
        }
        var log = Plugin.Instance.Log;
        BackupsTab.Forget();
        ManageTab.Forget();
        ReportSection.Forget();
        log.LogInfo($"Mod Manager window: opening the {_tab} tab, game loaded: {ui.S != null}");
        _body = ui.Modal(Title);
        log.LogInfo("Mod Manager window: the game made the modal");
        _overlay = GameUi.FindUp(_body, "overlay") ?? _body;
        Render();
        log.LogInfo("Mod Manager window: opened");
    }

    private static void Close()
    {
        GameUi.CloseModal(_overlay);
        _overlay = null;
        _body = null;
    }

    private static void Render()
    {
        var ui = ManagerHost.View;
        if (ui == null || _body == null) return;
        _body.Clear();
        var tabs = ui.Box(_body, "row subnav");
        AddTab(ui, tabs, "Manage", ManageTabId);
        AddTab(ui, tabs, "Mod configs", ConfigsTabId);
        AddTab(ui, tabs, "Backups", BackupsTabId);
        if (_tab == ManageTabId) ManageTab.Build(ui, _body);
        else if (_tab == BackupsTabId) BackupsTab.Build(ui, _body);
        else ConfigsTab.Build(ui, _body);
    }

    private static void AddTab(TycoonUI ui, VisualElement tabs, string label, string tabId)
    {
        var button = ui.Button(tabs, label, GameUi.Act(() =>
        {
            _tab = tabId;
            BackupsTab.Forget();
            ManageTab.Forget();
            _isDirty = true;
        }), false);
        if (tabId == _tab) button.AddToClassList("active");
    }
}

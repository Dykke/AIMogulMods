using System.Linq;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class HotkeyRow
{
    private static string? _capturing;

    public static void Add(TycoonUI ui, VisualElement parent, string hotkeyId)
    {
        var hotkeys = Plugin.Instance.Hotkeys;
        var row = ui.Box(parent, "row");
        var text = ui.Box(row, "column grow");
        ui.Text(text, hotkeys.LabelFor(hotkeyId));
        var conflicts = hotkeys.Conflicts(hotkeyId);
        if (conflicts.Count > 0) ui.Text(text, $"Same key as: {string.Join(", ", conflicts.Select(hotkeys.LabelFor))}", "small warn");

        if (_capturing == hotkeyId)
        {
            ui.Text(row, "Press a key (Esc cancels)", "small warn");
            return;
        }
        var key = hotkeys.KeyFor(hotkeyId);
        ui.Text(row, key.Length > 0 ? key : "none", "mono");
        ui.Button(row, "Set", GameUi.Act(() => Capture(hotkeyId)), false);
    }

    public static bool Matches(string hotkeyId, string search) =>
        Plugin.Instance.Hotkeys.LabelFor(hotkeyId).Contains(search, System.StringComparison.OrdinalIgnoreCase);

    public static void ResetAll()
    {
        _capturing = null;
        Plugin.Instance.Hotkeys.ResetAll();
        Plugin.Instance.Hotkeys.Save();
        ManagerWindow.Refresh();
    }

    private static void Capture(string hotkeyId)
    {
        _capturing = hotkeyId;
        ManagerWindow.Refresh();
        ManagerHost.CaptureNextKey(key =>
        {
            _capturing = null;
            if (key != null)
            {
                Plugin.Instance.Hotkeys.Bind(hotkeyId, key);
                Plugin.Instance.Hotkeys.Save();
                Plugin.Instance.Log.LogInfo($"Hotkey {hotkeyId} set to {key}");
            }
            ManagerWindow.Refresh();
        });
    }
}

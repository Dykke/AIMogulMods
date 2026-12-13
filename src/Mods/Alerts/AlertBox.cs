using System.Collections.Generic;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.Alerts;

internal static class AlertBox
{
    private static VisualElement? _overlay;

    public static bool IsOpen => GameUi.IsShown(_overlay);

    public static void Show(TycoonUI ui, IReadOnlyList<string> lines)
    {
        var body = ui.Modal("Paused");
        _overlay = GameUi.FindUp(body, "overlay") ?? body;
        foreach (var line in lines) ui.Text(body, line, "");
        ui.Button(body, "OK", GameUi.Act(Close), true);
    }

    public static void Close()
    {
        GameUi.CloseModal(_overlay);
        _overlay = null;
    }
}

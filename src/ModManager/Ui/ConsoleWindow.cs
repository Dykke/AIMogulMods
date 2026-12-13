using System.Linq;
using AIMogulMods.ModManager.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class ConsoleWindow
{
    private const string Title = "Console";

    private static VisualElement? _overlay;
    private static VisualElement? _body;
    private static volatile bool _isDirty;

    public static bool IsOpen => GameUi.IsShown(_overlay);

    public static void Hook()
    {
        Plugin.Instance.Lines.Added += _ => _isDirty = true;
        ManagerHost.Frame += () =>
        {
            if (!_isDirty) return;
            _isDirty = false;
            if (IsOpen) Render();
        };
    }

    public static void Toggle()
    {
        if (IsOpen)
        {
            GameUi.CloseModal(_overlay);
            _overlay = null;
            _body = null;
            return;
        }
        var ui = ManagerHost.View;
        if (ui == null)
        {
            Plugin.Instance.Log.LogWarning("The game UI is not ready yet, try again in a moment");
            return;
        }
        _body = ui.Modal(Title);
        _overlay = GameUi.FindUp(_body, "overlay") ?? _body;
        Render();
    }

    private static void Render()
    {
        var ui = ManagerHost.View;
        if (ui == null || _body == null) return;
        _body.Clear();
        var tools = ui.Box(_body, "row");
        ui.Text(tools, "Newest first. The full log is in console.log in the mod data folder.", "small muted grow");
        ui.Button(tools, "Copy", GameUi.Act(Copy), false);
        foreach (var line in Plugin.Instance.Lines.Lines.Reverse())
        {
            var entry = ui.Box(_body, "log-entry");
            var label = ui.Text(entry, Format(line), "mono");
            var token = TokenFor(line.Level);
            if (token != null && ManagerHost.Theme.Has(token)) label.style.color = new StyleColor(ManagerHost.Theme.Get(token));
        }
    }

    private static void Copy()
    {
        StytemCopyBuffer.systemCopyBuffer = string.Join("\n", Plugin.Instance.Lines.Lines.Select(Format));
        Plugin.Instance.Log.LogInfo("Console copied to the clipboard");
    }

    private static string Format(LogLine line) => $"{line.Time:HH:mm:ss} {line.Source}: {line.Text}";

    private static string? TokenFor(Core.LogLevel level) => level switch
    {
        Core.LogLevel.Error => "--orange",
        Core.LogLevel.Warn => "--amber",
        Core.LogLevel.Mod => "--cyan",
        _ => null,
    };
}

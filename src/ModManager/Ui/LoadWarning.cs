using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AIMogulMods.ModManager.Ui;

internal static class LoadWarning
{
    private const float DelaySeconds = 2f;
    private const float GiveUpSeconds = 30f;

    private static string? _message;
    private static float _showAt;

    public static int QueuedCount { get; private set; }

    public static void Queue(IReadOnlyList<string> missingIds)
    {
        var registry = Plugin.Instance.Registry;
        var shown = missingIds.Where(id => !RemovalRuntime.IsRemoving(id)).ToList();
        if (shown.Count == 0) return;
        QueuedCount++;
        var names = shown
            .Select(id => registry.Mods.FirstOrDefault(m => m.Info.Id == id)?.Info.Name ?? $"{id} (not installed)")
            .ToList();
        _message = $"This run was saved with {string.Join(", ", names)}, which is off now. Switch it on in the Mod Manager (Numpad /) or the run may not load or may play differently.";
        _showAt = Time.unscaledTime + DelaySeconds;
        Plugin.Instance.Log.LogWarning($"Modded runs: {_message}");
    }

    public static void OnFrame()
    {
        if (_message == null || Time.unscaledTime < _showAt) return;
        var ui = ManagerHost.View;
        if (ui != null)
        {
            ui.Notify(_message, false);
            _message = null;
        }
        else if (Time.unscaledTime > _showAt + GiveUpSeconds)
        {
            _message = null;
        }
    }
}

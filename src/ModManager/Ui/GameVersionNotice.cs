using System;
using AIMogulMods.ModManager.Core;
using UnityEngine;

namespace AIMogulMods.ModManager.Ui;

internal static class GameVersionNotice
{
    private const float DelaySeconds = 2f;

    private static bool _isShown;
    private static float _showAt;

    public static GameVersionWarning? Current { get; private set; }

    public static void Check(string? gameVersion)
    {
        Current = GameVersionCheck.For(gameVersion);
        _isShown = false;
        _showAt = 0f;
        if (Current != null) Plugin.Instance.Log.LogWarning(Current.Full);
    }

    public static void Read()
    {
        var log = Plugin.Instance.Log;
        try
        {
            var version = Application.version;
            log.LogInfo($"Game version {version}");
            Check(version);
        }
        catch (Exception e)
        {
            log.LogWarning($"The game version could not be read, so there is no warning about an untested one: {e.Message}");
        }
    }

    public static void OnFrame()
    {
        if (Current == null || _isShown) return;
        var ui = ManagerHost.View;
        if (ui == null) return;
        if (_showAt <= 0f) _showAt = Time.unscaledTime + DelaySeconds;
        if (Time.unscaledTime < _showAt) return;
        _isShown = true;
        ui.Notify(Current.Full, false);
    }
}

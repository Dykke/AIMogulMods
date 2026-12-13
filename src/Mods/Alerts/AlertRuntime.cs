using System;
using AIMogulMods.Alerts.Core;
using AIMogulMods.ModManager;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using BepInEx.Logging;
using UnityEngine;

namespace AIMogulMods.Alerts;

internal static class AlertRuntime
{
    private const int TicksPerDay = 12;
    private const float SwapSeconds = 10;

    private static readonly AlertEngine Engine = new();
    private static AlertBatch? _held;
    private static string? _gameId;
    private static long _day;
    private static IntPtr _shown;
    private static volatile bool _isLoaded;
    private static float _swapDeadline;
    private static bool _hasLoggedFailure;

    public static ManualLogSource Log { get; private set; } = null!;

    public static AlertBatch? LastBatch { get; private set; }

    public static void Start(ManualLogSource log)
    {
        Log = log;
        SnapshotReader.Reset();
        Forget();
    }

    public static void Stop()
    {
        AlertBox.Close();
        Forget();
    }

    public static void MarkLoaded() => _isLoaded = true;

    public static void OnFrame()
    {
        try
        {
            Tick();
        }
        catch (Exception e)
        {
            if (_hasLoggedFailure) return;
            _hasLoggedFailure = true;
            Log.LogError($"Alerts: the check failed, later failures are not logged: {e}");
        }
    }

    private static void Forget()
    {
        Engine.Reset();
        _held = null;
        _gameId = null;
        _day = 0;
        LastBatch = null;
        NoticeQueue.Shared.Drain();
    }

    private static void Tick()
    {
        var view = ManagerHost.View;
        var app = ManagerHost.App;
        if (view == null || app == null || app.IsLoading || !view.InGame) return;
        var sim = view.S;
        if (sim?.State == null) return;

        if (_isLoaded)
        {
            if (_swapDeadline <= 0) _swapDeadline = Time.unscaledTime + SwapSeconds;
            if (sim.Pointer == _shown && Time.unscaledTime < _swapDeadline) return;
            _isLoaded = false;
            _swapDeadline = 0;
            Forget();
        }
        _shown = sim.Pointer;

        var gameId = sim.State.gameId;
        var day = sim.State.tick / TicksPerDay;
        if (gameId != _gameId || day < _day) Baseline(SnapshotReader.Read(sim, day), gameId, day);
        else if (day > _day) Check(view, app, SnapshotReader.Read(sim, day), day);

        ShowHeld(view, app);
    }

    private static void Baseline(GameSnapshot snapshot, string gameId, long day)
    {
        Engine.Baseline(snapshot);
        _held = null;
        _gameId = gameId;
        _day = day;
        Log.LogInfo($"Alerts: watching a game from day {day}");
    }

    private static void Check(TycoonUI view, GameBootstrap app, GameSnapshot snapshot, long day)
    {
        _day = day;
        var settings = AlertConfig.Current();
        var batch = AlertDelivery.Plan(Engine.Check(snapshot, settings), settings);
        if (batch == null) return;

        LastBatch = batch;
        Log.LogInfo($"Alerts: {(batch.ShouldPause ? "pause" : "notify")} on day {day}: {string.Join(" | ", batch.AllLines)}");
        if (batch.ShouldPause)
        {
            app.SetSpeed(0);
            _held = _held == null ? batch : AlertDelivery.Merge(_held, batch);
        }
        else if (_held != null) _held = AlertDelivery.Merge(_held, batch);
        else view.Notify(string.Join(" ", batch.Lines), false);
    }

    private static void ShowHeld(TycoonUI view, GameBootstrap app)
    {
        if (_held == null || GameUi.IsShown(view.overlay)) return;
        var held = _held;
        _held = null;
        app.SetSpeed(0);
        AlertBox.Show(view, held.Lines);
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;

namespace AIMogulMods.ModManager;

internal sealed class RemovalRuntime : IRemovalHost
{
    private static readonly object Gate = new();
    private static readonly List<Action> MainThread = new();
    private static readonly RemovalFlow Flow = new(new RemovalRuntime(), () => DateTime.Now);

    public static bool IsRunning
    {
        get
        {
            lock (Gate) return Flow.Step != RemovalStep.Idle;
        }
    }

    public static string LastResult { get; private set; } = "";

    public static string LastSavePath { get; private set; } = "";

    internal static bool IsRemoving(string modId)
    {
        lock (Gate) return Flow.IsRemoving(modId);
    }

    internal static bool CanRemove(string modId) =>
        ResearchWriter.IdsOf(modId).Count > 0 || ModSave.Has(modId) || ModRemoval.IsRegistered(modId);

    internal static bool Start(string modId)
    {
        var app = ManagerHost.App;
        if (app == null || app.IsLoading || ManagerHost.View is not { InGame: true } || !CanRemove(modId)) return false;
        bool isStarted;
        lock (Gate) isStarted = Flow.Start(modId);
        if (isStarted)
        {
            LastResult = "";
            LastSavePath = "";
            ManagerLog.Write(LogLevel.Info, $"Mod removal: removing {NameOf(modId)} from this game");
        }
        return isStarted;
    }

    internal static void Saved(string path)
    {
        lock (Gate) Flow.Saved(path);
    }

    internal static void Loaded(string path, Simulation sim)
    {
        string modId;
        lock (Gate)
        {
            if (!Flow.ShouldClean(path)) return;
            modId = Flow.ModId;
        }
        var problem = Clean(modId, sim);
        lock (Gate) Flow.Cleaned(problem);
    }

    internal static void Tick()
    {
        Action[] actions;
        lock (Gate)
        {
            var app = ManagerHost.App;
            if (app != null && !app.IsLoading && ManagerHost.View is { InGame: true }) Flow.SessionReady();
            Flow.Tick();
            actions = MainThread.ToArray();
            MainThread.Clear();
        }
        foreach (var action in actions)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                ManagerLog.Write(LogLevel.Error, $"Mod removal: a step failed: {e}");
            }
        }
    }

    public void Save() => Later(() => ManagerHost.App?.Save());

    public bool BackUp(string savePath, string modId)
    {
        try
        {
            var isKept = SaveBackupRuntime.Store?.BackUpBeforeRemoval(savePath, NameOf(modId)) ?? false;
            if (isKept) ManagerLog.Write(LogLevel.Info, $"Mod removal: kept a copy of {Path.GetFileName(savePath)} before removing {NameOf(modId)}");
            return isKept;
        }
        catch (Exception e)
        {
            ManagerLog.Write(LogLevel.Error, $"Mod removal: the copy of {Path.GetFileName(savePath)} failed: {e}");
            return false;
        }
    }

    public bool IsOn(string modId) => Plugin.Instance.Settings.IsModEnabled(modId);

    public void Switch(string modId, bool isOn) => Later(() => Plugin.Instance.Registry.SetEnabled(modId, isOn));

    public void Load(string savePath) => Later(() => ManagerHost.App?.LoadFile(savePath));

    public void Report(bool isDone, string modId, string detail) => Later(() =>
    {
        var name = NameOf(modId);
        if (isDone)
        {
            ManagerLog.Write(LogLevel.Info, $"Mod removal: {name} removed, new save {Path.GetFileName(detail)}");
            LastSavePath = detail;
            LastResult = $"{name} was removed from this game. This is a new save; the old one is still in the Load list.";
        }
        else
        {
            ManagerLog.Write(LogLevel.Warn, $"Mod removal: {name} was not removed, {detail}");
            LastResult = $"{name} was not removed: {detail}. Your game is as it was.";
        }
        ManagerHost.View?.Notify(LastResult, !isDone);
    });

    private static string Clean(string modId, Simulation sim)
    {
        var name = NameOf(modId);
        try
        {
            var ids = new HashSet<string>(ResearchWriter.IdsOf(modId).Concat(ModRemoval.ResearchOf(modId)), StringComparer.Ordinal);
            if (ids.Count > 0) ManagerLog.Write(LogLevel.Info, $"Mod removal: removed the research of {name} from {ResearchRemoval.Run(sim, ids)}");
            ModSave.Forget(modId, sim);
            ModRemoval.CleanupOf(modId)?.Invoke(sim);
            return "";
        }
        catch (Exception e)
        {
            ManagerLog.Write(LogLevel.Error, $"Mod removal: cleaning {name} out of the game failed: {e}");
            return $"cleaning it out of the game failed ({e.Message})";
        }
    }

    private static string NameOf(string modId) =>
        Plugin.Instance.Registry.Mods.FirstOrDefault(mod => mod.Info.Id == modId)?.Info.Name ?? modId;

    private static void Later(Action action)
    {
        lock (Gate) MainThread.Add(action);
    }
}

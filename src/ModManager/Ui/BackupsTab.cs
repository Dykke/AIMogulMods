using System;
using System.Globalization;
using System.Linq;
using AIMogulMods.ModManager.Core;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class BackupsTab
{
    private const double BytesPerMegabyte = 1024 * 1024;

    private static string _status = "";
    private static bool _isStatusProblem;
    private static string _askedRun = "";

    public static void Build(TycoonUI ui, VisualElement body)
    {
        var settings = Plugin.Instance.Settings;
        var row = ui.Box(body, "row");
        var text = ui.Box(row, "column grow");
        ui.Text(text, "Back up saves");
        ui.Text(text, "While a mod is on: a run before its first mod, and its last 3 copies as you play.", "small muted");
        ui.Switch(row, settings.BackUpSaves, GameUi.Act(isOn =>
        {
            settings.BackUpSaves = isOn;
            settings.Save();
        }));
        ui.Text(body, _status.Length > 0 ? _status : " ", _isStatusProblem ? "small warn" : "small muted");

        var store = SaveBackupRuntime.Store;
        var entries = store?.List();
        if (entries == null || entries.Count == 0)
        {
            ui.Text(body, "No copies yet. One is made when you load a run with a mod on.", "muted");
            return;
        }
        foreach (var run in entries.GroupBy(e => e.RunId)) AddRun(ui, body, store!, run.Key, run.ToArray());
    }

    private static void AddRun(TycoonUI ui, VisualElement body, SaveBackups store, string runId, SaveBackup[] copies)
    {
        var company = copies.Select(c => c.Company).FirstOrDefault(c => c.Length > 0) ?? runId;
        var head = ui.Box(body, "row");
        var title = ui.Box(head, "column grow");
        ui.Text(title, company, "h3");
        if (copies[0].RunStarted is { } started)
            ui.Text(title, $"started {started.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}", "small muted");
        ui.Button(head, _askedRun == runId ? "Click again to delete" : "Delete copies", Act("delete the copies", () => Delete(store, runId, company)), false);

        foreach (var copy in copies.OrderByDescending(c => c.IsBeforeMods ? DateTime.MinValue : c.TakenAt))
        {
            var row = ui.Box(body, "row");
            var text = ui.Box(row, "column grow");
            var kind = copy.IsBeforeMods ? "Before mods" : copy.RemovedMod.Length > 0 ? $"Before removing {copy.RemovedMod}" : "While playing";
            ui.Text(text, copy.GameDate.Length > 0 ? $"{kind}, game date {copy.GameDate}" : kind);
            var size = (copy.Bytes / BytesPerMegabyte).ToString("0.#", CultureInfo.InvariantCulture);
            ui.Text(text, $"copied {copy.TakenAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}, {size} MB", "small muted");
            ui.Button(row, "Restore", Act("restore the copy", () => Restore(store, copy, company)), false);
        }
    }

    private static void Restore(SaveBackups store, SaveBackup copy, string company)
    {
        _askedRun = "";
        var path = store.Restore(copy);
        if (path == null)
        {
            Report("The copy could not be restored, see the log", true);
            return;
        }
        Plugin.Instance.Log.LogInfo($"Save backup: restored {copy.SaveName} as {System.IO.Path.GetFileName(path)}");
        Report($"Added to the Load list as the newest manual save of {company}. Nothing was overwritten.", false);
    }

    private static void Delete(SaveBackups store, string runId, string company)
    {
        if (_askedRun != runId)
        {
            _askedRun = runId;
            ManagerWindow.Refresh();
            return;
        }
        _askedRun = "";
        if (store.Delete(runId)) Report($"Deleted the copies of {company}. The saves themselves are untouched.", false);
        else Report("The copies could not be deleted, see the log", true);
    }

    public static void Forget()
    {
        _status = "";
        _isStatusProblem = false;
        _askedRun = "";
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
            Plugin.Instance.Log.LogError($"Save backup: could not {operation}: {e}");
            Report($"Could not {operation}: {e.Message}", true);
        }
    });
}

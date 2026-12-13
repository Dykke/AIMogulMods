using System;
using System.IO;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class ReportSection
{
    private const string Issues = "github.com/Dykke/AIMogulMods/issues";

    private static string _status = "";
    private static bool _isStatusProblem;

    public static void Add(TycoonUI ui, VisualElement body)
    {
        ui.Text(body, "Report a problem", "h3");
        var row = ui.Box(body, "row");
        var text = ui.Box(row, "column grow");
        ui.Text(text, "Packs the logs, your mod list and mod settings into one zip.");
        ui.Text(text, "Your user and computer names are taken out. Nothing is sent.", "small muted");
        ui.Button(row, "Make report", GameUi.Act(Make), false);
        ui.Text(body, _status.Length > 0 ? _status : " ", _isStatusProblem ? "small warn" : "small muted");
    }

    public static void Forget()
    {
        _status = "";
        _isStatusProblem = false;
    }

    private static void Make()
    {
        try
        {
            var path = ProblemReportRuntime.Make();
            Plugin.Instance.Log.LogInfo($"Problem report: saved {Path.GetFileName(path)}");
            _status = $"Saved {Path.GetFileName(path)}. Attach it to a new issue at {Issues}";
            _isStatusProblem = false;
        }
        catch (Exception e)
        {
            Plugin.Instance.Log.LogError($"Problem report: could not be made: {e}");
            _status = $"The report could not be made: {e.Message}";
            _isStatusProblem = true;
        }
        ManagerWindow.Refresh();
    }
}

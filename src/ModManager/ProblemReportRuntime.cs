using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using UnityEngine;

namespace AIMogulMods.ModManager;

internal static class ProblemReportRuntime
{
    private const string PlayerFolder = "reports";
    private const string IsolatedFolder = "mod-reports";

    public static string Make()
    {
        var app = ManagerHost.App ?? throw new InvalidOperationException("the game is not ready yet");
        var folder = app.IsolatedData
            ? Path.Combine(app.SavesRoot, IsolatedFolder)
            : Path.Combine(Plugin.Instance.DataDir, PlayerFolder);
        var filter = new PrivacyFilter(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Environment.UserName, Environment.MachineName);
        var path = ProblemReport.Write(folder, DateTime.Now, Entries(app), filter);
        if (!app.IsolatedData) Show(path);
        return path;
    }

    private static List<ReportEntry> Entries(GameBootstrap app)
    {
        var data = Plugin.Instance.DataDir;
        var playerLog = Application.consoleLogPath;
        var consoleLog = Path.Combine(data, "console.log");
        return new List<ReportEntry>
        {
            ReportEntry.Of("mods.txt", ModList()),
            ReportEntry.Of("system.txt", SystemPage(app)),
            ReportEntry.FromFile("logs/BepInEx-LogOutput.log", Path.Combine(BepInEx.Paths.BepInExRootPath, "LogOutput.log")),
            ReportEntry.FromFile("logs/Player.log", playerLog),
            ReportEntry.FromFile("logs/Player-prev.log", Path.Combine(Path.GetDirectoryName(playerLog) ?? "", "Player-prev.log")),
            ReportEntry.FromFile("logs/console.log", consoleLog),
            ReportEntry.FromFile("logs/console-prev.log", LogRotation.PreviousOf(consoleLog)),
            ReportEntry.FromFile("settings/settings.json", Path.Combine(data, "settings.json")),
            ReportEntry.FromFile("settings/hotkeys.json", Path.Combine(data, "hotkeys.json")),
        };
    }

    private static string ModList()
    {
        var owner = Plugin.Instance;
        var registry = owner.Registry;
        var text = new StringBuilder()
            .AppendLine($"{Plugin.Name} {Plugin.Version}")
            .AppendLine($"AI Mogul {Application.version}, {(GameVersionNotice.Current == null ? "a tested version" : "not a tested version")}")
            .AppendLine($"Safe mode: {YesNo(registry.IsSafeMode)}")
            .AppendLine($"Disable all mods: {YesNo(owner.Settings.DisableAll)}")
            .AppendLine($"Back up saves: {YesNo(owner.Settings.BackUpSaves)}")
            .AppendLine($"In a game: {YesNo(ManagerHost.View is { InGame: true })}")
            .AppendLine()
            .AppendLine("Mods");
        foreach (var mod in registry.Mods)
            text.AppendLine($"- {mod.Info.Name} {mod.Info.Version} ({mod.Info.Id}): {ManageTab.StateOf(registry, mod.Info.Id).Text}");
        text.AppendLine().AppendLine("Not managed");
        foreach (var plugin in LoadedPlugins.Unmanaged())
            text.AppendLine($"- {plugin.Name} {plugin.Version} ({plugin.Guid})");
        return text.ToString();
    }

    private static string SystemPage(GameBootstrap app)
    {
        try
        {
            return DiagnosticsExport.SystemPage(app, app.rootPath);
        }
        catch (Exception e)
        {
            Plugin.Instance.Log.LogWarning($"Problem report: the game's system page failed, it is left out: {e}");
            return $"The game's system page failed: {e.Message}";
        }
    }

    private static void Show(string path)
    {
        try
        {
            DiagnosticsExport.Reveal(path);
        }
        catch (Exception e)
        {
            Plugin.Instance.Log.LogWarning($"Problem report: the folder could not be opened: {e}");
        }
    }

    private static string YesNo(bool value) => value ? "yes" : "no";
}

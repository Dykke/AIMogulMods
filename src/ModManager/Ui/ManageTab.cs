using System.Linq;
using AIMogulMods.ModManager.Core;
using AITycoon.Runtime;
using BepInEx.Unity.IL2CPP;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class ManageTab
{
    private static string _confirming = "";

    public static void Forget() => _confirming = "";

    public static void Build(TycoonUI ui, VisualElement body)
    {
        var owner = Plugin.Instance;
        var registry = owner.Registry;
        var asked = registry.Mods.FirstOrDefault(mod => mod.Info.Id == _confirming);
        if (asked != null && IsGameOpen())
        {
            BuildConfirm(ui, body, asked);
            return;
        }
        _confirming = "";

        if (registry.IsSafeMode)
        {
            ui.Text(body, "Safe mode: the game did not start cleanly twice in a row, so every mod is off for this session. Restart the game to try again.", "warn");
        }

        if (GameVersionNotice.Current is { } untested) ui.Text(body, untested.Full, "warn");

        var all = ui.Box(body, "row");
        ui.Text(all, "Disable all mods", "grow");
        ui.Switch(all, owner.Settings.DisableAll, GameUi.Act(isOn => registry.SetDisableAll(isOn)));

        ui.Text(body, "Mods", "h3");
        if (registry.Mods.Count == 0) ui.Text(body, "No mods installed yet.", "muted");
        foreach (var mod in registry.Mods) AddModRow(ui, body, registry, mod);

        AddUnmanaged(ui, body);
        AddPatchList(ui, body);
        ReportSection.Add(ui, body);
    }

    private static void AddUnmanaged(TycoonUI ui, VisualElement body)
    {
        var others = LoadedPlugins.Unmanaged();
        if (others.Count == 0) return;
        ui.Text(body, "Not managed", "h3");
        foreach (var plugin in others)
        {
            var row = ui.Box(body, "row");
            ui.Text(row, $"{plugin.Name} {plugin.Version}", "grow");
            ui.Text(row, plugin.Guid, "small muted");
        }
    }

    private static void AddPatchList(TycoonUI ui, VisualElement body)
    {
        ui.Text(body, "Shared game code", "h3");
        var patched = PatchList.Read();
        if (patched == null)
        {
            ui.Text(body, "The list of patched game code could not be read. The console says why.", "small warn");
            return;
        }

        var shared = PatchOwners.Shared(patched, PatchList.OwnerNames());
        if (shared.Count == 0) ui.Text(body, "No two mods change the same game code.", "muted");
        foreach (var method in shared)
        {
            var row = ui.Box(body, "row");
            ui.Text(row, method.Method, "grow");
            ui.Text(row, string.Join(", ", method.Owners), "small");
        }

        var ours = PatchOwners.ByOwner(patched, Plugin.Guid);
        if (ours.Count > 0) ui.Text(body, $"The Mod Manager patches for every mod: {string.Join(", ", ours)}.", "small muted");
        ui.Text(body, "Mods that change the game without Harmony are not seen here.", "small muted");
    }

    private static void AddModRow(TycoonUI ui, VisualElement body, ModRegistry registry, IManagedMod mod)
    {
        var id = mod.Info.Id;
        var row = ui.Box(body, "row");
        var text = ui.Box(row, "column grow");
        ui.Text(text, $"{mod.Info.Name} {mod.Info.Version}", "strong");
        ui.Text(text, $"by {mod.Info.Author}", "small muted");
        var (state, css) = StateOf(registry, id);
        ui.Text(row, state, css);
        if (IsGameOpen() && RemovalRuntime.CanRemove(id))
            ui.Button(row, "Remove from this game", GameUi.Act(() => Ask(id)), false).SetEnabled(!RemovalRuntime.IsRunning);
        ui.Switch(row, Plugin.Instance.Settings.IsModEnabled(id), GameUi.Act(isOn => registry.SetEnabled(id, isOn)));
    }

    private static void BuildConfirm(TycoonUI ui, VisualElement body, IManagedMod mod)
    {
        var id = mod.Info.Id;
        var name = mod.Info.Name;
        ui.Text(body, $"Remove {name} from this game?", "h3");
        ui.Text(body, $"Removed: {RemovedText(id)}.");
        ui.Text(body, "Stays: money spent and earned, and what it already placed in your company, such as chips in servers.");
        ui.Text(body, "Your game is backed up first, then saved as a new save.");
        ui.Text(body, $"{name} is switched off afterwards.");
        var buttons = ui.Box(body, "row");
        ui.Box(buttons, "grow");
        ui.Button(buttons, "Cancel", GameUi.Act(() => Ask("")), false);
        ui.Button(buttons, "Remove", GameUi.Act(() => Remove(id)), true);
    }

    private static string RemovedText(string id)
    {
        var parts = new System.Collections.Generic.List<string>();
        if (ResearchWriter.IdsOf(id).Count > 0 || ModRemoval.ResearchOf(id).Count > 0) parts.Add("its research (yours and every rival's)");
        if (ModSave.Has(id) || ModRemoval.CleanupOf(id) != null) parts.Add("everything it keeps with this game");
        return string.Join(", ", parts);
    }

    private static void Ask(string id)
    {
        _confirming = id;
        ManagerWindow.Refresh();
    }

    private static void Remove(string id)
    {
        _confirming = "";
        if (!RemovalRuntime.Start(id)) ManagerHost.View?.Notify("The mod could not be removed now. Try again once the game is running.", true);
        ManagerWindow.Refresh();
    }

    private static bool IsGameOpen() =>
        ManagerHost.View is { InGame: true } && ManagerHost.App is { IsLoading: false };

    internal static (string Text, string Css) StateOf(ModRegistry registry, string id)
    {
        if (registry.IsFailed(id)) return ($"failed: {registry.FailureFor(id)}", "small bad");
        if (registry.IsRunning(id)) return ("running", "small good");
        if (registry.IsSafeMode) return ("safe mode", "small warn");
        return ("off", "small muted");
    }
}

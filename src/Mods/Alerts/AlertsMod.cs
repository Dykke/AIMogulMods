using System;
using AIMogulMods.Alerts.Core;
using AIMogulMods.ModManager;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;
using BepInEx;
using HarmonyLib;

namespace AIMogulMods.Alerts;

[BepInPlugin(Guid, "Alerts", "0.2.0")]
[BepInDependency(Plugin.Guid)]
public sealed class AlertsMod : ManagedMod
{
    public const string Guid = "zicarius.aimogulmods.alerts";

    public override ModInfo Info { get; } = new(
        "alerts",
        "Alerts",
        "0.2.0",
        "zicarius",
        AlertSettingsSpecs.All(),
        Array.Empty<HotkeySpec>());

    public override void ApplySetting(string key, object value)
    {
        if (key == AlertSettingsSpecs.CashBelowKey) AlertConfig.CashBelow = Convert.ToDouble(value);
        else if (key == AlertSettingsSpecs.MonthsBelowKey) AlertConfig.MonthsBelow = Convert.ToDouble(value);
        else if (AlertSettingsSpecs.Kinds.TryGetValue(key, out var kind) && Enum.TryParse<AlertMode>(value as string, out var mode)) AlertConfig.SetMode(kind, mode);
    }

    protected override void OnEnabled()
    {
        AlertRuntime.Start(Log);
        var load = AccessTools.Method(typeof(SaveStore), "Load");
        if (load == null) Log.LogError("Alerts: SaveStore.Load not found, a loaded game may report old things as new");
        else Patches.Patch(load, postfix: new HarmonyMethod(typeof(SaveStoreLoadPatch), "Postfix"));
        ManagerHost.Frame += AlertRuntime.OnFrame;
    }

    protected override void OnDisabled()
    {
        ManagerHost.Frame -= AlertRuntime.OnFrame;
        AlertRuntime.Stop();
    }
}

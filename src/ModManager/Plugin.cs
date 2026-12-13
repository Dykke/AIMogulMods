using System;
using System.IO;
using AIMogulMods.ModManager.Core;
using AIMogulMods.ModManager.Patches;
using AIMogulMods.ModManager.Ui;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace AIMogulMods.ModManager;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BasePlugin
{
    public const string Guid = "zicarius.aimogulmods.modmanager";
    public const string Name = "Mod Manager";
    public const string Version = ModManagerApi.Version;

    public static Plugin Instance { get; private set; } = null!;

    public string DataDir { get; private set; } = "";

    internal SettingsStore Settings { get; private set; } = null!;

    internal HotkeyMap Hotkeys { get; private set; } = null!;

    internal ProfileStore Profiles { get; private set; } = null!;

    internal LogBuffer Lines { get; private set; } = null!;

    internal ModRegistry Registry { get; private set; } = null!;

    internal CrashGuard Guard { get; private set; } = null!;

    public bool IsModRunning(string modId) => Registry.IsRunning(modId);

    public override void Load()
    {
        Instance = this;
        DataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AIMogulMods");
        Settings = new SettingsStore(DataDir);
        Settings.Load();
        Hotkeys = new HotkeyMap(DataDir);
        Hotkeys.Load();
        Profiles = new ProfileStore(DataDir);
        Lines = new LogBuffer();
        Registry = new ModRegistry(Settings, Hotkeys, Lines);
        var consoleLog = Path.Combine(DataDir, "console.log");
        LogRotation.Keep(consoleLog);
        var listener = new ManagerLogListener(Lines, consoleLog, Registry);
        BepInEx.Logging.Logger.Listeners.Add(listener);

        if (listener.FileProblem != null) Log.LogWarning($"console.log is not written: {listener.FileProblem}");
        if (Settings.LoadProblem != null) Log.LogWarning(Settings.LoadProblem);

        Guard = new CrashGuard(DataDir);
        var start = Guard.Begin();
        if (start.IsSafeMode)
        {
            Registry.EnterSafeMode();
            Log.LogWarning($"Safe mode: the last {start.CrashedStarts} starts ended before {CrashGuard.HealthySeconds:0} s of running, so every mod is off for this session");
        }

        var harmony = new Harmony(Guid);
        SteamServicePatch.Apply(harmony);
        SaveTagPatches.Apply(harmony);
        MenuButtonPatches.Apply(harmony);
        SaveDataPatches.Apply(harmony);
        SaveBackupPatches.Apply(harmony);
        RemovalPatches.Apply(harmony);
        ResearchPatches.Apply(harmony);
        SessionPatches.Apply(harmony);
        GameClockPatches.Apply(harmony);
        GameVersionNotice.Read();
        ManagerHost.Frame += LoadWarning.OnFrame;
        ManagerHost.Frame += GameVersionNotice.OnFrame;
        ManagerWindow.Hook();
        ConsoleWindow.Hook();
        ManagerHost.ManagerHotkey += OnManagerHotkey;
        AddComponent<ManagerHost>();
        Log.LogInfo($"{Name} {Version} loaded, data in {DataDir}");
    }

    private static void OnManagerHotkey(string hotkeyId)
    {
        switch (hotkeyId)
        {
            case HotkeyMap.ManagerId:
                ManagerWindow.Toggle(ManagerWindow.ManageTabId);
                break;
            case HotkeyMap.ConfigsId:
                ManagerWindow.Toggle(ManagerWindow.ConfigsTabId);
                break;
            case HotkeyMap.ConsoleId:
                ConsoleWindow.Toggle();
                break;
        }
    }
}

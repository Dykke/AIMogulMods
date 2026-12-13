using System;
using System.IO;
using System.Linq;
using AIMogulMods.ModManager.Core;

namespace AIMogulMods.ModManager;

internal static class SaveBackupRuntime
{
    private const string PlayerFolder = "backups";
    private const string IsolatedFolder = "mod-backups";

    private static SaveBackups? _store;
    private static string _root = "";
    private static bool _hasLoggedFailure;

    public static SaveBackups? Store
    {
        get
        {
            var app = ManagerHost.App;
            if (app == null) return null;
            var root = app.IsolatedData
                ? Path.Combine(app.SavesRoot, IsolatedFolder)
                : Path.Combine(Plugin.Instance.DataDir, PlayerFolder);
            if (_store == null || _root != root)
            {
                _root = root;
                _store = new SaveBackups(root, ManagerLog.Write, () => DateTime.Now);
            }
            return _store;
        }
    }

    private static bool IsWanted =>
        Plugin.Instance.Settings.BackUpSaves
        && (Plugin.Instance.Registry.RunningIds().Any() || LoadedPlugins.Unmanaged().Count > 0);

    public static void Loading(string path) => Run(path, store =>
    {
        if (store.BackUpBeforeMods(path)) Log($"Save backup: kept {Path.GetFileName(path)} as it was before mods");
        else if (store.BackUpRolling(path)) Log($"Save backup: kept a copy of {Path.GetFileName(path)}");
    });

    public static void Saved(string path) => Run(path, store =>
    {
        if (store.BackUpIfDue(path)) Log($"Save backup: kept a copy of the run of {Path.GetFileName(path)}");
    });

    private static void Run(string path, Action<SaveBackups> action)
    {
        try
        {
            if (!IsWanted) return;
            var store = Store;
            if (store != null) action(store);
        }
        catch (Exception e)
        {
            if (_hasLoggedFailure) return;
            _hasLoggedFailure = true;
            Plugin.Instance.Log.LogError($"Save backup: keeping a copy of {Path.GetFileName(path)} failed, later failures are not logged: {e}");
        }
    }

    private static void Log(string text) => Plugin.Instance.Log.LogInfo(text);
}

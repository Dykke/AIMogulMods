using System;
using System.IO;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;

namespace AIMogulMods.ModManager;

public static class ModSave
{
    private static readonly ModSaveClaims Claims = new();

    private static readonly Lazy<KnownSuffixes> Known = new(() => new KnownSuffixes(Plugin.Instance.DataDir, ManagerLog.Write));

    private static readonly ModSaveGame<Simulation> Game = new(id => Plugin.Instance.Registry.IsRunning(id), ManagerLog.Write);

    public static bool Register<T>(IManagedMod mod, ModSaveFile<T> file, Func<Simulation, T?> capture, Action<Simulation, T?> apply) where T : class, IVersioned
    {
        var id = mod.Info.Id;
        var refusal = Claims.Claim(id, mod.AssemblyName, file.Suffix);
        if (refusal != null)
        {
            ManagerLog.Write(LogLevel.Warn, $"{id}: save data refused, {refusal}; the mod runs without saving");
            return false;
        }
        Remember(id, file.Suffix);
        Game.Add(id, new ModSaveBinding<T, Simulation>(id, file, capture, apply, ManagerLog.Write));
        return true;
    }

    internal static void Save(string operation, string savePath, Simulation sim) => Game.Save(operation, savePath, sim);

    internal static void Load(string savePath, Simulation sim) => Game.Load(savePath, sim);

    internal static void NewGame(Simulation sim) => Game.NewGame(sim);

    internal static bool Has(string modId) => Game.Has(modId);

    internal static void Forget(string modId, Simulation sim) => Game.Reset(modId, sim);

    internal static void Delete(string savePath)
    {
        Game.Delete(savePath);
        var removed = Known.Value.RemoveFor(savePath);
        if (removed > 0) ManagerLog.Write(LogLevel.Info, $"Mod kit: the game deleted {Path.GetFileName(savePath)}, removed {removed} more file(s) of mods that did not run this session");
    }

    private static void Remember(string modId, string suffix)
    {
        try
        {
            Known.Value.Add(suffix);
        }
        catch (Exception e)
        {
            ManagerLog.Write(LogLevel.Warn, $"{modId}: the suffix {suffix} could not be remembered, its file is not removed with a deleted save once the mod is off: {e.Message}");
        }
    }
}

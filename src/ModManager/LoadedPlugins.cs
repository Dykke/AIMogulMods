using System.Collections.Generic;
using System.Linq;
using AIMogulMods.ModManager.Core;
using BepInEx.Unity.IL2CPP;

namespace AIMogulMods.ModManager;

internal static class LoadedPlugins
{
    public static IReadOnlyList<LoadedPlugin> Unmanaged()
    {
        var registered = Plugin.Instance.Registry.Mods;
        var loaded = IL2CPPChainloader.Instance.Plugins.Values
            .Select(p => new LoadedPlugin(p.Metadata.GUID, p.Metadata.Name, p.Metadata.Version.ToString(), p.Instance is IManagedMod mod && registered.Contains(mod)))
            .ToList();
        return UnmanagedPlugins.Of(loaded, Plugin.Guid);
    }
}

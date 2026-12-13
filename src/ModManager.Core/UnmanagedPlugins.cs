using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal static class UnmanagedPlugins
{
    public static IReadOnlyList<LoadedPlugin> Of(IEnumerable<LoadedPlugin> loaded, string managerGuid) =>
        loaded.Where(p => !p.IsRegistered && p.Guid != managerGuid).ToList();

    public static string IdOf(LoadedPlugin plugin) => plugin.Guid.Replace(' ', '_');

    public static string LabelOf(LoadedPlugin plugin) => $"{IdOf(plugin)} {plugin.Version}";

    public static IReadOnlyList<string> IdsOf(IEnumerable<LoadedPlugin> plugins) => plugins.Select(IdOf).ToList();

    public static IReadOnlyList<string> LabelsOf(IEnumerable<LoadedPlugin> plugins) => plugins.Select(LabelOf).ToList();
}

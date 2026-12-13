using System;
using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal sealed class ModSaveClaims
{
    private static readonly Dictionary<string, string> Reserved = new(StringComparer.OrdinalIgnoreCase)
    {
        [".gpufab"] = "gpufab",
        [".rivals"] = "airival",
        [".appstudio"] = "appstudio",
        [".mods"] = "modmanager",
    };

    private readonly Dictionary<string, string> _bySuffix = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _byMod = new(StringComparer.Ordinal);
    private readonly object _gate = new();

    public string? Claim(string modId, string assemblyName, string suffix)
    {
        lock (_gate)
        {
            if (Reserved.TryGetValue(suffix, out var owner)
                && (owner != modId || !assemblyName.StartsWith(ReservedModIds.OwnAssemblyPrefix, StringComparison.OrdinalIgnoreCase)))
                return $"the suffix {suffix} is reserved for the mod {owner}";
            if (_bySuffix.TryGetValue(suffix, out var holder) && holder != modId)
                return $"the suffix {suffix} is already used by the mod {holder}";
            if (_byMod.TryGetValue(modId, out var own) && !string.Equals(own, suffix, StringComparison.OrdinalIgnoreCase))
                return $"the mod {modId} already keeps save data under {own}, a mod has one suffix";

            _bySuffix[suffix] = modId;
            _byMod[modId] = suffix;
            return null;
        }
    }
}

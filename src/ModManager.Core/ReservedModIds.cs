using System;
using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal static class ReservedModIds
{
    public const string OwnAssemblyPrefix = "AIMogulMods.";

    private static readonly HashSet<string> Ids = new(StringComparer.OrdinalIgnoreCase)
    {
        "gpufab",
        "alerts",
        "airival",
        "appstudio",
        "modmanager",
    };

    public static bool IsRefused(string modId, string assemblyName) =>
        Ids.Contains(modId) && !assemblyName.StartsWith(OwnAssemblyPrefix, StringComparison.OrdinalIgnoreCase);
}

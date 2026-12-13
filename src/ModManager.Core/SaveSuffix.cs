using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace AIMogulMods.ModManager.Core;

internal static class SaveSuffix
{
    private const string GameOwnedPrefix = ".damaged";

    private static readonly Regex Shape = new(@"^\.[a-z0-9][a-z0-9_-]{0,31}$", RegexOptions.CultureInvariant);

    private static readonly HashSet<string> GameOwned = new() { ".bak", ".tmp", ".json" };

    public static bool IsAllowed(string? suffix) =>
        suffix != null && Shape.IsMatch(suffix) && !GameOwned.Contains(suffix) && !suffix.StartsWith(GameOwnedPrefix, StringComparison.Ordinal);

    public static int RemoveFiles(string savePath, string suffix)
    {
        var sidecar = Path.GetFileName(savePath + suffix);
        var folder = Path.GetDirectoryName(Path.GetFullPath(savePath));
        if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) return 0;

        var removed = 0;
        foreach (var file in Directory.GetFiles(folder, sidecar + "*"))
        {
            var name = Path.GetFileName(file);
            var isOurs = name == sidecar || name == sidecar + ".tmp" || name.StartsWith(sidecar + ".bad-", StringComparison.Ordinal);
            if (!isOurs) continue;

            File.Delete(file);
            removed++;
        }
        return removed;
    }
}

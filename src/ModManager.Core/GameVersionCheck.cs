using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal static class GameVersionCheck
{
    public static readonly IReadOnlyList<string> Tested = new[] { "1.0.11" };

    public static GameVersionWarning? For(string? gameVersion)
    {
        var version = gameVersion?.Trim();
        if (string.IsNullOrEmpty(version) || Tested.Contains(version)) return null;
        return new GameVersionWarning(
            $"AI Mogul {version} has not been tested with these mods (tested with {string.Join(", ", Tested)}). Mods stay on, but may not work right. Back up your saves and check for a newer release.",
            $"Not tested with AI Mogul {version}");
    }
}

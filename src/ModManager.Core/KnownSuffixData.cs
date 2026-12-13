using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal sealed class KnownSuffixData : IVersioned
{
    public int Version { get; set; } = KnownSuffixes.CurrentVersion;

    public List<string> Suffixes { get; set; } = new();
}

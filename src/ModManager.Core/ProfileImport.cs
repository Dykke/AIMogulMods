using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal sealed record ProfileImport(
    bool IsOk,
    string Error,
    string SuggestedName,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> Values,
    int SkippedEntries);

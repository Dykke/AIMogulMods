using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal static class PatchOwners
{
    public static string NameOf(string ownerId, IReadOnlyDictionary<string, string> names)
    {
        var best = names.Keys
            .Where(id => ownerId == id || ownerId.StartsWith(id + ".", StringComparison.Ordinal))
            .OrderByDescending(id => id.Length)
            .FirstOrDefault();
        return best == null ? ownerId : names[best];
    }

    public static IReadOnlyList<PatchedMethod> Shared(IEnumerable<PatchedMethod> patched, IReadOnlyDictionary<string, string> names) =>
        patched
            .Select(m => new PatchedMethod(m.Method, m.Owners.Select(o => NameOf(o, names)).Distinct().OrderBy(n => n, StringComparer.Ordinal).ToList()))
            .Where(m => m.Owners.Count > 1)
            .OrderBy(m => m.Method, StringComparer.Ordinal)
            .ToList();

    public static IReadOnlyList<string> ByOwner(IEnumerable<PatchedMethod> patched, string ownerId) =>
        patched
            .Where(m => m.Owners.Any(o => o == ownerId || o.StartsWith(ownerId + ".", StringComparison.Ordinal)))
            .Select(m => m.Method)
            .Distinct()
            .OrderBy(m => m, StringComparer.Ordinal)
            .ToList();
}

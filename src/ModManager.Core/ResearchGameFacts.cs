using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal sealed record ResearchGameFacts(
    IReadOnlyDictionary<string, string> TechLines,
    IReadOnlyCollection<string> SideTechs,
    IReadOnlyCollection<string> Lines,
    IReadOnlyDictionary<string, IReadOnlyList<string>> BranchLines,
    string FirstTech);

using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal sealed record ResearchPlan(
    IReadOnlyList<PlannedTech> Techs,
    IReadOnlyList<PlannedLine> Lines,
    IReadOnlyList<PlannedBranch> Branches,
    IReadOnlyList<PlannedHeading> Headings,
    IReadOnlyList<ResearchSkip> Skipped,
    IReadOnlyList<ResearchSkip> Moved)
{
    public IReadOnlyList<string> Blocked(bool isPlayer) =>
        Techs.Where(tech => isPlayer || !tech.Item.RivalsMayResearch).Select(tech => tech.Item.Id).ToList();
}

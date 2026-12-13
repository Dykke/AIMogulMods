using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

public sealed record ResearchItem(string Id, string Name, string Description, ResearchPlace Place, IReadOnlyList<ResearchStageSpec> Stages)
{
    public string After { get; init; } = "";
    public bool RivalsMayResearch { get; init; }
}

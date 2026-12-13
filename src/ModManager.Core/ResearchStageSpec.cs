namespace AIMogulMods.ModManager.Core;

public sealed record ResearchStageSpec(string Id, string Name, double WorkDays, int Staff, string Kind = "design", bool NeedsCompute = false);

namespace AIMogulMods.ModManager.Core;

internal sealed record PlannedTech(string ModId, ResearchItem Item, string LineId, string After, string Parent, bool IsSide);

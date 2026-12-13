namespace AIMogulMods.ModManager.Core;

internal sealed record PlacementSupport(bool NewLines, bool ExtraBranches, bool SideResearch, int MaxExtraBranches)
{
    public static PlacementSupport All { get; } = new(true, true, true, 3);
}

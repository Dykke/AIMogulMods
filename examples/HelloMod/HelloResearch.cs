using System.Collections.Generic;
using AIMogulMods.ModManager.Core;

namespace AIMogulMods.HelloMod;

public static class HelloResearch
{
    public const string Basics = "hello_existing";
    public const string Letters = "hello_line";
    public const string Parcels = "hello_mods";
    public const string Office = "hello_own";
    public const string Stamps = "hello_side";

    public static readonly string[] Ids = { Basics, Letters, Parcels, Office, Stamps };

    private const string Root = "distributed";
    private const string FromGpuFab = "silicon_gen1";

    public static IReadOnlyList<ResearchItem> Items() => new[]
    {
        Item(Basics, "Hello basics", "In one of the game's own lines.", ResearchPlace.ExistingLine("training"), Root),
        Item(Letters, "Hello letters", "In a new line under one of the game's branches.", ResearchPlace.NewLine("efficiency", "hello_letters", "Hello letters"), Root),
        Item(Parcels, "Hello parcels", "In the Mods branch that mods share, after another mod's research.", ResearchPlace.ModsBranch("hello_parcels", "Hello parcels"), FromGpuFab),
        Item(Office, "Hello office", "In a branch of this mod's own.", ResearchPlace.OwnBranch("hello", "Hello", "hello_office", "Hello office"), ""),
        Item(Stamps, "Hello stamps", "Side research under a major.", ResearchPlace.Under(Root), ""),
    };

    private static ResearchItem Item(string id, string name, string description, ResearchPlace place, string after) =>
        new(id, name, description, place, new[] { new ResearchStageSpec(id + "_design", "Design", 30, 2) }) { After = after };
}

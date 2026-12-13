using System.Linq;
using Xunit;
using static AIMogulMods.ModManager.Core.Tests.ResearchFake;

namespace AIMogulMods.ModManager.Core.Tests;

public class ResearchHeadingTests
{
    private static ResearchPlan Build(params (string ModId, ResearchItem Item)[] items) => ResearchRules.Build(items, Game(), PlacementSupport.All);

    private static ResearchPlace Own => ResearchPlace.OwnBranch("mine", "Mine", "robots", "Robots");

    [Fact]
    public void A_mods_own_branch_is_headed_on_the_item_that_starts_it() =>
        Assert.Equal(("x", "Mine"), Build(("a", Item("y", Own, "x")), ("a", Item("x", Own))).Headings.Select(h => (h.TechId, h.Name)).Single());

    [Fact]
    public void The_mods_branch_is_headed_once_for_two_mods() =>
        Assert.Equal("Mods", Build(("a", Item("x", ResearchPlace.ModsBranch("one", "One"))), ("b", Item("y", ResearchPlace.ModsBranch("two", "Two")))).Headings.Single().Name);

    [Fact]
    public void A_new_line_in_a_game_branch_gets_no_heading() =>
        Assert.Empty(Build(("a", Item("x", ResearchPlace.NewLine("efficiency", "chips", "Chips")))).Headings);
}

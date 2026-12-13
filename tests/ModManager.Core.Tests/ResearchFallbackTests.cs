using System.Linq;
using Xunit;
using static AIMogulMods.ModManager.Core.Tests.ResearchFake;

namespace AIMogulMods.ModManager.Core.Tests;

public class ResearchFallbackTests
{
    private static readonly PlacementSupport NoNewLines = PlacementSupport.All with { NewLines = false };
    private static readonly PlacementSupport NoExtraBranches = PlacementSupport.All with { ExtraBranches = false };
    private static readonly PlacementSupport NoSide = PlacementSupport.All with { SideResearch = false };
    private static readonly PlacementSupport TwoExtra = PlacementSupport.All with { MaxExtraBranches = 2 };

    private static ResearchPlan Build(PlacementSupport support, params (string ModId, ResearchItem Item)[] items) =>
        ResearchRules.Build(items, Game(), support);

    private static ResearchPlace ModsLine => ResearchPlace.ModsBranch("chips", "Chips");

    private static ResearchPlace Own(string branch) => ResearchPlace.OwnBranch(branch, branch, branch + "_line", "Line");

    [Fact]
    public void Without_new_lines_an_item_joins_the_line_it_follows()
    {
        var plan = Build(NoNewLines, ("a", Item("x", ModsLine, "transformer")));

        Assert.Equal(("base", 0, 0), (plan.Techs.Single().LineId, plan.Lines.Count, plan.Branches.Count));
    }

    [Fact]
    public void Without_new_lines_an_item_that_follows_nothing_joins_training() =>
        Assert.Equal("training", Build(NoNewLines, ("a", Item("x", ModsLine))).Techs.Single().LineId);

    [Fact]
    public void Without_extra_branches_a_line_goes_to_the_branch_it_follows() =>
        Assert.Equal("foundation", Build(NoExtraBranches, ("a", Item("x", ModsLine, "transformer"))).Lines.Single().BranchId);

    [Fact]
    public void Without_extra_branches_a_line_that_follows_nothing_goes_to_efficiency()
    {
        var plan = Build(NoExtraBranches, ("a", Item("x", Own("mine"))));

        Assert.Equal(("efficiency", 0), (plan.Lines.Single().BranchId, plan.Branches.Count));
    }

    [Fact]
    public void A_line_follows_a_kit_line_into_its_branch()
    {
        var first = ResearchPlace.NewLine("agents", "fleet", "Fleet");

        var plan = Build(NoExtraBranches, ("a", Item("x", first)), ("a", Item("y", ModsLine, "x")));

        Assert.Equal("agents", plan.Lines.Last().BranchId);
    }

    [Fact]
    public void Own_branches_over_the_cap_move_to_the_mods_branch()
    {
        var plan = Build(TwoExtra, ("a", Item("x", Own("one"))), ("b", Item("y", Own("two"))));

        Assert.Equal(new[] { ("one_line", "one"), ("two_line", "mods") }, plan.Lines.Select(line => (line.LineId, line.BranchId)));
    }

    [Fact]
    public void A_branch_under_the_cap_takes_more_than_one_item() =>
        Assert.Empty(Build(TwoExtra, ("a", Item("x", Own("one"))), ("a", Item("y", Own("one"), "x"))).Moved);

    [Fact]
    public void Without_side_research_the_item_is_a_major_after_it()
    {
        var tech = Build(NoSide, ("a", Item("x", ResearchPlace.Under("distributed")))).Techs.Single();

        Assert.Equal(("training", "distributed", "", false), (tech.LineId, tech.After, tech.Parent, tech.IsSide));
    }

    [Fact]
    public void A_moved_item_says_why() =>
        Assert.Equal("x", Build(NoNewLines, ("a", Item("x", ModsLine))).Moved.Single().Id);

    [Fact]
    public void An_item_placed_as_asked_is_not_listed_as_moved() =>
        Assert.Empty(Build(PlacementSupport.All, ("a", Item("x", ModsLine))).Moved);

    [Fact]
    public void A_taken_branch_id_still_goes_under_mods_when_branches_are_limited() =>
        Assert.Equal("mods", Build(TwoExtra, ("a", Item("x", Own("one"))), ("b", Item("y", Own("efficiency")))).Lines.Last().BranchId);
}

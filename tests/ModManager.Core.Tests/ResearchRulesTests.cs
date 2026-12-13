using System;
using System.Linq;
using Xunit;
using static AIMogulMods.ModManager.Core.Tests.ResearchFake;

namespace AIMogulMods.ModManager.Core.Tests;

public class ResearchRulesTests
{
    private static ResearchPlan Build(params (string ModId, ResearchItem Item)[] items) => ResearchRules.Build(items, Game(), PlacementSupport.All);

    private static ResearchPlace Training => ResearchPlace.ExistingLine("training");

    [Fact]
    public void An_item_in_a_game_line_is_planned_there() =>
        Assert.Equal("training", Build(("a", Item("x", Training, "distributed"))).Techs.Single().LineId);

    [Fact]
    public void A_major_never_gets_a_parent() =>
        Assert.Equal("", Build(("a", Item("x", Training, "distributed"))).Techs.Single().Parent);

    [Fact]
    public void An_id_the_game_has_is_skipped() =>
        Assert.Equal("distributed", Build(("a", Item("distributed", Training))).Skipped.Single().Id);

    [Fact]
    public void The_first_mod_by_id_keeps_a_shared_id() =>
        Assert.Equal("a", Build(("b", Item("x", Training)), ("a", Item("x", Training))).Techs.Single().ModId);

    [Fact]
    public void An_item_after_a_missing_one_is_moved() =>
        Assert.Equal("x", Build(("a", Item("x", Training, "nothing"))).Moved.Single().Id);

    [Fact]
    public void An_item_after_a_missing_one_hangs_from_the_first_research() =>
        Assert.Equal("transformer", Build(("a", Item("x", Training, "nothing"))).Techs.Single().After);

    [Fact]
    public void An_item_after_a_moved_one_keeps_following_it() =>
        Assert.Equal("x", Build(("a", Item("x", Training, "nothing")), ("a", Item("y", Training, "x"))).Techs.Last().After);

    [Fact]
    public void Items_are_ordered_after_what_they_follow() =>
        Assert.Equal(new[] { "x", "y" }, Build(("a", Item("y", Training, "x")), ("a", Item("x", Training))).Techs.Select(t => t.Item.Id));

    [Fact]
    public void Of_two_items_that_follow_each_other_the_first_is_moved() =>
        Assert.Equal("x", Build(("a", Item("x", Training, "y")), ("a", Item("y", Training, "x"))).Moved.Single().Id);

    [Fact]
    public void An_item_with_no_stages_is_skipped()
    {
        var bare = Item("x", Training) with { Stages = Array.Empty<ResearchStageSpec>() };

        Assert.Equal("x", Build(("a", bare)).Skipped.Single().Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void A_stage_with_no_work_is_skipped(double workDays) =>
        Assert.Empty(Build(("a", Item("x", Training, "", workDays))).Techs);

    [Fact]
    public void A_new_line_is_planned_once_for_two_items()
    {
        var place = ResearchPlace.NewLine("efficiency", "chips", "Chips");

        Assert.Single(Build(("a", Item("x", place)), ("a", Item("y", place, "x"))).Lines);
    }

    [Fact]
    public void A_new_line_with_a_game_line_id_joins_that_line() =>
        Assert.Equal("training", Build(("a", Item("x", ResearchPlace.NewLine("efficiency", "training", "Mine")))).Techs.Single().LineId);

    [Fact]
    public void A_joined_line_is_not_planned_again() =>
        Assert.Empty(Build(("a", Item("x", ResearchPlace.NewLine("efficiency", "training", "Mine")))).Lines);

    [Fact]
    public void A_new_line_in_an_unknown_branch_goes_under_the_fallback_branch() =>
        Assert.Equal("efficiency", Build(("a", Item("x", ResearchPlace.NewLine("nowhere", "chips", "Chips")))).Lines.Single().BranchId);

    [Fact]
    public void Another_mods_line_id_is_shared()
    {
        var place = ResearchPlace.NewLine("efficiency", "chips", "Chips");

        Assert.Equal(new[] { "chips", "chips" }, Build(("a", Item("x", place)), ("b", Item("y", place))).Techs.Select(t => t.LineId));
    }

    [Fact]
    public void Another_mods_branch_id_sends_the_line_under_mods()
    {
        var first = ResearchPlace.OwnBranch("mine", "Mine", "one", "One");
        var second = ResearchPlace.OwnBranch("mine", "Mine", "two", "Two");

        Assert.Equal("mods", Build(("a", Item("x", first)), ("b", Item("y", second))).Lines.Last().BranchId);
    }

    [Fact]
    public void A_clash_says_why() =>
        Assert.Equal("x", Build(("a", Item("x", ResearchPlace.NewLine("efficiency", "training", "Mine")))).Moved.Single().Id);

    [Fact]
    public void A_new_line_with_no_line_id_is_skipped() =>
        Assert.Empty(Build(("a", Item("x", ResearchPlace.NewLine("efficiency", " ", "Chips")))).Techs);

    [Fact]
    public void The_mods_branch_is_planned_once_for_two_mods()
    {
        var plan = Build(("a", Item("x", ResearchPlace.ModsBranch("one", "One"))), ("b", Item("y", ResearchPlace.ModsBranch("two", "Two"))));

        Assert.Equal("mods", plan.Branches.Single().BranchId);
    }

    [Fact]
    public void An_own_branch_with_a_game_branch_id_goes_under_mods() =>
        Assert.Equal("mods", Build(("a", Item("x", ResearchPlace.OwnBranch("efficiency", "Mine", "chips", "Chips")))).Lines.Single().BranchId);

    [Fact]
    public void Side_research_takes_its_majors_line_and_parent()
    {
        var tech = Build(("a", Item("x", ResearchPlace.Under("distributed")))).Techs.Single();

        Assert.Equal(("training", "distributed", "distributed", true), (tech.LineId, tech.Parent, tech.After, tech.IsSide));
    }

    [Fact]
    public void An_unknown_existing_line_moves_to_the_fallback_line() =>
        Assert.Equal("training", Build(("a", Item("x", ResearchPlace.ExistingLine("nowhere")))).Techs.Single().LineId);

    [Fact]
    public void An_item_that_comes_after_nothing_hangs_from_the_first_research() =>
        Assert.Equal("transformer", Build(("a", Item("x", Training))).Techs.Single().After);

    [Fact]
    public void A_major_after_the_games_side_research_is_skipped() =>
        Assert.Empty(Build(("a", Item("x", Training, "distributed_tuning"))).Techs);

    [Fact]
    public void A_major_after_a_mods_side_research_is_skipped() =>
        Assert.Equal("y", Build(("a", Item("x", ResearchPlace.Under("distributed"))), ("a", Item("y", Training, "x"))).Skipped.Single().Id);

    [Fact]
    public void An_item_with_no_place_is_skipped() =>
        Assert.Empty(Build(("a", Item("x", null!))).Techs);

    [Fact]
    public void An_item_whose_stage_list_is_null_is_skipped() =>
        Assert.Empty(Build(("a", Item("x", Training) with { Stages = null! })).Techs);

    [Fact]
    public void Research_under_a_missing_major_becomes_a_major() =>
        Assert.False(Build(("a", Item("x", ResearchPlace.Under("nothing")))).Techs.Single().IsSide);

    [Fact]
    public void Research_under_a_missing_major_joins_the_fallback_line() =>
        Assert.Equal("training", Build(("a", Item("x", ResearchPlace.Under("nothing")))).Techs.Single().LineId);

    [Fact]
    public void Side_research_under_a_game_minor_is_skipped() =>
        Assert.Empty(Build(("a", Item("x", ResearchPlace.Under("distributed_tuning")))).Techs);

    [Fact]
    public void Side_research_under_side_research_is_skipped() =>
        Assert.Equal("y", Build(("a", Item("x", ResearchPlace.Under("distributed"))), ("a", Item("y", ResearchPlace.Under("x")))).Skipped.Single().Id);

    [Fact]
    public void Side_research_takes_the_line_of_a_kit_major()
    {
        var plan = Build(("a", Item("y", ResearchPlace.Under("x"))), ("a", Item("x", ResearchPlace.NewLine("efficiency", "chips", "Chips"))));

        Assert.Equal("chips", plan.Techs.Last().LineId);
    }

    [Fact]
    public void Side_research_that_also_comes_after_something_else_is_skipped() =>
        Assert.Empty(Build(("a", Item("x", ResearchPlace.Under("distributed"), "transformer"))).Techs);

    [Fact]
    public void The_first_mod_by_id_keeps_a_line_even_when_its_item_waits()
    {
        var place = ResearchPlace.NewLine("efficiency", "chips", "Chips");

        var plan = Build(("a", Item("x", place, "y")), ("b", Item("y", Training)), ("b", Item("z", place)));

        Assert.Equal("z", plan.Moved.Single().Id);
    }

    [Fact]
    public void Side_research_under_a_null_major_is_skipped() =>
        Assert.Equal("x", Build(("a", Item("x", ResearchPlace.Under(null!)))).Skipped.Single().Id);

    [Fact]
    public void A_new_line_in_a_null_branch_is_skipped() =>
        Assert.Equal("x", Build(("a", Item("x", ResearchPlace.NewLine(null!, "chips", "Chips")))).Skipped.Single().Id);

    [Fact]
    public void A_branch_that_would_get_no_line_is_not_planned()
    {
        var first = ResearchPlace.NewLine("efficiency", "chips", "Chips");
        var second = ResearchPlace.OwnBranch("mine", "Mine", "chips", "Chips");

        Assert.Empty(Build(("a", Item("x", first)), ("a", Item("y", second, "x"))).Branches);
    }
}

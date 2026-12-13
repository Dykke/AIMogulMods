using System.Linq;
using Xunit;
using static AIMogulMods.ModManager.Core.Tests.ResearchFake;

namespace AIMogulMods.ModManager.Core.Tests;

public class ResearchGuardTests
{
    private static ResearchPlan Build(params (string ModId, ResearchItem Item)[] items) => ResearchRules.Build(items, Game(), PlacementSupport.All);

    private static ResearchPlace Training => ResearchPlace.ExistingLine("training");

    private static ResearchItem WithStages(params ResearchStageSpec[] stages) => Item("x", Training) with { Stages = stages };

    [Fact]
    public void A_stage_with_no_id_is_skipped() =>
        Assert.Empty(Build(("a", WithStages(new ResearchStageSpec("", "Design", 30, 2)))).Techs);

    [Fact]
    public void Two_stages_with_one_id_are_skipped() =>
        Assert.Empty(Build(("a", WithStages(new ResearchStageSpec("s", "Design", 30, 2), new ResearchStageSpec("s", "Build", 30, 2)))).Techs);

    [Fact]
    public void A_stage_with_no_staff_is_skipped() =>
        Assert.Empty(Build(("a", WithStages(new ResearchStageSpec("s", "Design", 30, 0)))).Techs);

    [Fact]
    public void Auto_research_never_picks_an_added_item() =>
        Assert.Equal(new[] { "x" }, Build(("a", Item("x", Training) with { RivalsMayResearch = true })).Blocked(true));

    [Fact]
    public void Rivals_leave_an_added_item_alone() =>
        Assert.Equal(new[] { "x" }, Build(("a", Item("x", Training))).Blocked(false));

    [Fact]
    public void Rivals_may_research_an_item_that_allows_it() =>
        Assert.Empty(Build(("a", Item("x", Training) with { RivalsMayResearch = true })).Blocked(false));

    [Fact]
    public void A_skipped_item_is_not_blocked() =>
        Assert.Empty(Build(("a", Item("x", Training) with { Stages = System.Array.Empty<ResearchStageSpec>() })).Blocked(false));
}

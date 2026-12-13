using System.Linq;
using Xunit;

namespace AIMogulMods.Alerts.Core.Tests;

public class DeliveryTests
{
    private static readonly Alert Paused = new(AlertKind.NoResearch, "research", "research");
    private static readonly Alert Told = new(AlertKind.PlanWithoutModel, "plan-1", "Free");

    private static AlertBatch Many(int count) =>
        AlertDelivery.Plan(Enumerable.Range(1, count).Select(i => new Alert(AlertKind.ModelNotInPlan, $"m{i}", $"m{i}")).ToList(), AlertSettings.Default)!;

    [Fact]
    public void No_alerts_make_no_batch()
    {
        Assert.Null(AlertDelivery.Plan(new Alert[0], AlertSettings.Default));
    }

    [Fact]
    public void One_pause_alert_pauses_the_whole_batch()
    {
        var batch = AlertDelivery.Plan(new[] { Told, Paused }, AlertSettings.Default)!;

        Assert.Equal((true, 2), (batch.ShouldPause, batch.Lines.Count));
    }

    [Fact]
    public void Notify_alerts_alone_do_not_pause()
    {
        Assert.False(AlertDelivery.Plan(new[] { Told }, AlertSettings.Default)!.ShouldPause);
    }

    [Fact]
    public void A_long_list_is_cut_and_counted()
    {
        var lines = Many(20).Lines;

        Assert.Equal((8, "and 13 more."), (lines.Count, lines[^1]));
    }

    [Fact]
    public void A_list_that_fits_is_not_cut()
    {
        Assert.Equal("m8 is not in any consumer plan.", Many(8).Lines[^1]);
    }

    [Fact]
    public void Merged_batches_keep_the_pause()
    {
        var first = AlertDelivery.Plan(new[] { Paused }, AlertSettings.Default)!;
        var second = AlertDelivery.Plan(new[] { Told }, AlertSettings.Default)!;

        Assert.True(AlertDelivery.Merge(second, first).ShouldPause);
    }

    [Fact]
    public void Merged_batches_count_every_hidden_line()
    {
        Assert.Equal("and 33 more.", AlertDelivery.Merge(Many(20), Many(20)).Lines[^1]);
    }

    [Theory]
    [InlineData(AlertKind.NoResearch, "No research is running.")]
    [InlineData(AlertKind.ModelNotInPlan, "Nova 2 is not in any consumer plan.")]
    [InlineData(AlertKind.ModelNotOnApi, "Nova 2 is not on the API.")]
    [InlineData(AlertKind.LowCash, "Cash is low, Nova 2.")]
    [InlineData(AlertKind.ResearchFinished, "Research finished: Nova 2.")]
    [InlineData(AlertKind.TrainingFinished, "Nova 2 finished training.")]
    [InlineData(AlertKind.ConstructionFinished, "Nova 2 is built.")]
    [InlineData(AlertKind.ChipDesignFinished, "Chip design finished: Nova 2.")]
    [InlineData(AlertKind.ServersShort, "Serving pool Nova 2 is short of servers.")]
    [InlineData(AlertKind.ApiContractsNotServed, "Nova 2 has API contracts but no API deployment.")]
    [InlineData(AlertKind.PlanWithoutModel, "Plan Nova 2 has no model serving it.")]
    [InlineData(AlertKind.BuyoutOffer, "Nova 2 made a buyout offer.")]
    [InlineData(AlertKind.RelayOffer, "Nova 2 is waiting for your answer on a discount.")]
    [InlineData(AlertKind.RivalModelAhead, "Nova 2 scores above your best model.")]
    public void A_line_names_its_subject(AlertKind kind, string line)
    {
        Assert.Equal(line, AlertText.Line(new Alert(kind, "id", "Nova 2")));
    }
}

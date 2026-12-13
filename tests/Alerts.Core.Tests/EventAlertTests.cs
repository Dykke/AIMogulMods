using System;
using Xunit;
using static AIMogulMods.Alerts.Core.Tests.Snapshots;

namespace AIMogulMods.Alerts.Core.Tests;

public class EventAlertTests
{
    private static readonly NamedFact[] Offer = { new("o1", "OpenBrain") };

    private readonly AlertEngine _engine = new();

    private static GameSnapshot WithRival(long day, double? best, double score) =>
        Quiet(day) with { PlayerBestScore = best, RivalModels = new[] { new RivalFact("rm1", "Gruk", score) } };

    private static GameSnapshot WithSite(long day, bool isBuilding) =>
        Quiet(day) with { Sites = new[] { new SiteFact("dc1", "Des Moines DC 1", isBuilding) } };

    private static GameSnapshot WithModel(long day, ModelStage stage) =>
        Quiet(day) with { Models = new[] { Model("m1", stage: stage) } };

    [Fact]
    public void A_baseline_keeps_the_same_day_silent()
    {
        _engine.Baseline(Idle(1));

        Assert.Empty(_engine.Check(Idle(1), AlertSettings.Default));
    }

    [Fact]
    public void The_day_after_a_baseline_reports_a_condition_already_true()
    {
        _engine.Baseline(Idle(1));

        Assert.Equal(new[] { AlertKind.NoResearch }, Kinds(_engine.Check(Idle(2), AlertSettings.Default)));
    }

    [Fact]
    public void The_day_after_a_baseline_reports_what_happened_since()
    {
        _engine.Baseline(Quiet(1));

        Assert.Equal(new[] { AlertKind.BuyoutOffer }, Kinds(_engine.Check(Quiet(2) with { BuyoutOffers = Offer }, AlertSettings.Default)));
    }

    [Fact]
    public void Finished_things_are_known_on_the_first_check()
    {
        var now = WithRival(1, 50, 60) with { FinishedResearch = new[] { new NamedFact("x", "MoE") }, BuyoutOffers = Offer };

        Assert.Empty(_engine.Check(now, AlertSettings.Default));
    }

    [Fact]
    public void A_new_research_result_is_reported()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);

        var found = _engine.Check(Quiet(2) with { FinishedResearch = new[] { new NamedFact("x", "MoE") } }, AlertSettings.Default);

        Assert.Equal(new Alert(AlertKind.ResearchFinished, "x", "MoE"), Assert.Single(found));
    }

    [Fact]
    public void A_model_that_leaves_training_is_reported()
    {
        _engine.Check(WithModel(1, ModelStage.Training), AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.TrainingFinished }, Kinds(_engine.Check(WithModel(2, ModelStage.Evaluating), AlertSettings.Default)));
    }

    [Fact]
    public void A_cancelled_training_is_not_reported()
    {
        _engine.Check(WithModel(1, ModelStage.Training), AlertSettings.Default);

        Assert.Empty(_engine.Check(Quiet(2), AlertSettings.Default));
    }

    [Fact]
    public void A_site_that_stops_building_is_reported()
    {
        _engine.Check(WithSite(1, true), AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.ConstructionFinished }, Kinds(_engine.Check(WithSite(2, false), AlertSettings.Default)));
    }

    [Fact]
    public void A_cancelled_site_is_not_reported()
    {
        _engine.Check(WithSite(1, true), AlertSettings.Default);

        Assert.Empty(_engine.Check(Quiet(2), AlertSettings.Default));
    }

    [Fact]
    public void A_new_buyout_offer_is_reported()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.BuyoutOffer }, Kinds(_engine.Check(Quiet(2) with { BuyoutOffers = Offer }, AlertSettings.Default)));
    }

    [Fact]
    public void A_new_relay_offer_is_reported()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.RelayOffer }, Kinds(_engine.Check(Quiet(2) with { RelayOffers = Offer }, AlertSettings.Default)));
    }

    [Fact]
    public void A_rival_that_overtakes_you_is_reported()
    {
        _engine.Check(WithRival(1, 50, 40), AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.RivalModelAhead }, Kinds(_engine.Check(WithRival(2, 50, 60), AlertSettings.Default)));
    }

    [Fact]
    public void The_strongest_rival_is_the_one_named()
    {
        _engine.Check(WithRival(1, 50, 40), AlertSettings.Default);
        var two = new[] { new RivalFact("rm2", "Mid", 55), new RivalFact("rm3", "Top", 70) };

        var found = _engine.Check(Quiet(2) with { PlayerBestScore = 50, RivalModels = two }, AlertSettings.Default);

        Assert.Equal(new Alert(AlertKind.RivalModelAhead, "rm3", "Top"), Assert.Single(found));
    }

    [Fact]
    public void A_stronger_rival_is_silent_while_you_are_still_behind()
    {
        _engine.Check(WithRival(1, 50, 40), AlertSettings.Default);
        _engine.Check(WithRival(2, 50, 60), AlertSettings.Default);
        var more = new[] { new RivalFact("rm1", "Gruk", 60), new RivalFact("rm2", "Zorp", 90) };

        Assert.Empty(_engine.Check(Quiet(3) with { PlayerBestScore = 50, RivalModels = more }, AlertSettings.Default));
    }

    [Fact]
    public void Being_overtaken_again_after_leading_is_reported()
    {
        _engine.Check(WithRival(1, 50, 40), AlertSettings.Default);
        _engine.Check(WithRival(2, 50, 60), AlertSettings.Default);
        _engine.Check(WithRival(3, 80, 60), AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.RivalModelAhead }, Kinds(_engine.Check(WithRival(4, 80, 90), AlertSettings.Default)));
    }

    [Fact]
    public void Being_behind_at_a_load_is_silent()
    {
        _engine.Baseline(WithRival(1, 50, 60));

        Assert.Empty(_engine.Check(WithRival(2, 50, 70), AlertSettings.Default));
    }

    [Fact]
    public void A_day_without_a_rating_does_not_forget_you_were_ahead()
    {
        _engine.Check(WithRival(1, 50, 40), AlertSettings.Default);
        _engine.Check(Quiet(2) with { RivalModels = null }, AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.RivalModelAhead }, Kinds(_engine.Check(WithRival(3, 50, 60), AlertSettings.Default)));
    }

    [Fact]
    public void A_new_rival_model_below_your_best_is_silent()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);

        Assert.Empty(_engine.Check(WithRival(2, 50, 40), AlertSettings.Default));
    }

    [Fact]
    public void Rivals_are_silent_while_you_have_nothing_on_sale()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);

        Assert.Empty(_engine.Check(WithRival(2, null, 60), AlertSettings.Default));
    }

    [Fact]
    public void Fab_notices_are_reported()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);
        var now = Quiet(2) with { FabBuilt = new[] { new NamedFact("fab:0", "The GPU fab") }, DesignsDone = new[] { new NamedFact("c1", "Fab Chip 2") } };

        Assert.Equal(new[] { AlertKind.ConstructionFinished, AlertKind.ChipDesignFinished }, Kinds(_engine.Check(now, AlertSettings.Default)));
    }

    [Fact]
    public void An_event_that_is_off_is_not_reported()
    {
        var off = With(AlertKind.BuyoutOffer, AlertMode.Off);
        _engine.Check(Quiet(1), off);

        Assert.Empty(_engine.Check(Quiet(2) with { BuyoutOffers = Offer }, off));
    }

    [Fact]
    public void After_reset_the_next_check_is_a_first_check()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);
        _engine.Reset();

        Assert.Empty(_engine.Check(Quiet(2) with { BuyoutOffers = Offer }, AlertSettings.Default));
    }

    [Fact]
    public void Another_game_id_is_a_first_check()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);

        Assert.Empty(_engine.Check(Quiet(2) with { GameId = "g2", BuyoutOffers = Offer }, AlertSettings.Default));
    }

    [Fact]
    public void An_earlier_day_is_a_first_check()
    {
        _engine.Check(Quiet(10), AlertSettings.Default);

        Assert.Empty(_engine.Check(Quiet(2) with { BuyoutOffers = Offer }, AlertSettings.Default));
    }

    [Fact]
    public void A_list_that_was_unreadable_last_time_is_not_all_new()
    {
        _engine.Check(Quiet(1) with { BuyoutOffers = null }, AlertSettings.Default);

        Assert.Empty(_engine.Check(Quiet(2) with { BuyoutOffers = Offer }, AlertSettings.Default));
    }

    private static readonly NamedFact[] Leak = { new("app1", "Pilot: customer data leaked.") };

    private Alert OneAfterAQuietDay(GameSnapshot next)
    {
        _engine.Check(Quiet(1), AlertSettings.Default);
        return Assert.Single(_engine.Check(next, AlertSettings.Default));
    }

    [Fact]
    public void An_app_incident_is_reported_in_its_own_words() =>
        Assert.Equal("Pilot: customer data leaked.", AlertText.Line(OneAfterAQuietDay(Quiet(2) with { AppIncidents = Leak })));

    [Fact]
    public void An_app_incident_is_its_own_kind() =>
        Assert.Equal(AlertKind.AppIncident, OneAfterAQuietDay(Quiet(2) with { AppIncidents = Leak }).Kind);

    [Fact]
    public void App_news_is_reported_as_a_frontier_warning() =>
        Assert.Equal(AlertKind.AppFrontier, OneAfterAQuietDay(Quiet(2) with { AppNews = new[] { new NamedFact("app1", "Pilot is ready for beta.") } }).Kind);

    [Fact]
    public void An_app_incident_pauses_by_default() => Assert.Equal(AlertMode.Pause, AlertSettings.Default.ModeOf(AlertKind.AppIncident));

    [Fact]
    public void An_app_warning_only_notifies_by_default() => Assert.Equal(AlertMode.Notify, AlertSettings.Default.ModeOf(AlertKind.AppFrontier));
}

using System;
using System.Linq;
using Xunit;
using static AIMogulMods.Alerts.Core.Tests.Snapshots;

namespace AIMogulMods.Alerts.Core.Tests;

public class StandingAlertTests
{
    private readonly AlertEngine _engine = new();

    [Fact]
    public void No_research_is_reported_when_every_job_is_paused()
    {
        var found = _engine.Check(Quiet(1) with { Research = new[] { new ResearchFact("r1", true) } }, AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.NoResearch }, Kinds(found));
    }

    [Fact]
    public void Unreadable_research_is_not_no_research()
    {
        Assert.Empty(_engine.Check(Quiet(1) with { Research = null }, AlertSettings.Default));
    }

    [Fact]
    public void A_condition_is_reported_once_while_it_lasts()
    {
        _engine.Check(Idle(1), AlertSettings.Default);

        Assert.Empty(_engine.Check(Idle(2), AlertSettings.Default));
    }

    [Fact]
    public void A_condition_is_reported_again_after_it_ended()
    {
        _engine.Check(Idle(1), AlertSettings.Default);
        _engine.Check(Quiet(2), AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.NoResearch }, Kinds(_engine.Check(Idle(3), AlertSettings.Default)));
    }

    [Fact]
    public void An_unreadable_day_does_not_make_a_condition_new_again()
    {
        _engine.Check(Idle(1), AlertSettings.Default);
        _engine.Check(Quiet(2) with { Research = null }, AlertSettings.Default);

        Assert.Empty(_engine.Check(Idle(3), AlertSettings.Default));
    }

    [Fact]
    public void Each_model_out_of_a_plan_is_its_own_subject()
    {
        _engine.Check(Quiet(1) with { Models = new[] { Model("m1", isInPlan: false) } }, AlertSettings.Default);

        var found = _engine.Check(Quiet(2) with { Models = new[] { Model("m1", isInPlan: false), Model("m2", isInPlan: false) } }, AlertSettings.Default);

        Assert.Equal(new[] { "m2" }, Ids(found));
    }

    [Fact]
    public void A_model_in_training_needs_no_plan()
    {
        var found = _engine.Check(Quiet(1) with { Models = new[] { Model("m1", isInPlan: false, stage: ModelStage.Training) } }, AlertSettings.Default);

        Assert.Empty(found);
    }

    [Fact]
    public void Api_off_is_silent_when_no_model_is_on_the_api()
    {
        Assert.Empty(_engine.Check(Quiet(1) with { Models = new[] { Model("m1") } }, AlertSettings.Default));
    }

    [Fact]
    public void Api_off_is_reported_when_another_model_is_on()
    {
        var found = _engine.Check(Quiet(1) with { Models = new[] { Model("m1", isApiOn: true), Model("m2") } }, AlertSettings.Default);

        Assert.Equal(new[] { (AlertKind.ModelNotOnApi, "m2") }, found.Select(a => (a.Kind, a.SubjectId)));
    }

    [Fact]
    public void Cash_under_the_amount_is_reported()
    {
        var settings = AlertSettings.Default with { CashBelow = 1_000_000 };

        var found = _engine.Check(Quiet(1) with { Cash = 999_999 }, settings);

        Assert.Equal("under $1,000,000", Assert.Single(found).Subject);
    }

    [Fact]
    public void Months_left_under_the_number_is_reported()
    {
        var found = _engine.Check(Quiet(1) with { Cash = 200, LastMonthCost = 100 }, AlertSettings.Default);

        Assert.Equal("about 2 months left", Assert.Single(found).Subject);
    }

    [Fact]
    public void One_month_left_is_singular()
    {
        var found = _engine.Check(Quiet(1) with { Cash = 100, LastMonthCost = 100 }, AlertSettings.Default);

        Assert.Equal("about 1 month left", Assert.Single(found).Subject);
    }

    [Fact]
    public void Under_one_month_is_said_in_words()
    {
        var found = _engine.Check(Quiet(1) with { Cash = 99, LastMonthCost = 100 }, AlertSettings.Default);

        Assert.Equal("less than a month left", Assert.Single(found).Subject);
    }

    [Fact]
    public void Months_are_silent_while_making_a_profit()
    {
        Assert.Empty(_engine.Check(Quiet(1) with { Cash = 200, LastMonthCost = 50, LastMonthRevenue = 100 }, AlertSettings.Default));
    }

    [Fact]
    public void Negative_cash_is_reported()
    {
        var found = _engine.Check(Quiet(1) with { Cash = -1 }, AlertSettings.Default);

        Assert.Equal("below zero", Assert.Single(found).Subject);
    }

    [Fact]
    public void Nothing_is_checked_until_the_day_advances()
    {
        _engine.Check(Quiet(1), AlertSettings.Default);

        Assert.Empty(_engine.Check(Idle(1), AlertSettings.Default));
    }

    [Fact]
    public void An_alert_that_is_off_is_not_reported()
    {
        Assert.Empty(_engine.Check(Idle(1), With(AlertKind.NoResearch, AlertMode.Off)));
    }

    [Fact]
    public void Switching_an_alert_on_reports_a_condition_already_true()
    {
        _engine.Check(Idle(1), With(AlertKind.NoResearch, AlertMode.Off));

        Assert.Equal(new[] { AlertKind.NoResearch }, Kinds(_engine.Check(Idle(2), With(AlertKind.NoResearch, AlertMode.Notify))));
    }

    [Fact]
    public void A_short_serving_pool_is_reported()
    {
        var found = _engine.Check(Quiet(1) with { ShortPools = new[] { new NamedFact("p1", "API Pool") } }, AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.ServersShort }, Kinds(found));
    }

    [Fact]
    public void Contracts_without_a_deployment_are_reported()
    {
        var found = _engine.Check(Quiet(1) with { UnservedContracts = new[] { new NamedFact("m1", "Nova") } }, AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.ApiContractsNotServed }, Kinds(found));
    }

    [Fact]
    public void A_plan_without_a_model_is_reported()
    {
        var found = _engine.Check(Quiet(1) with { PlansWithoutModel = new[] { new NamedFact("plan-1", "Free") } }, AlertSettings.Default);

        Assert.Equal(new[] { AlertKind.PlanWithoutModel }, Kinds(found));
    }
}

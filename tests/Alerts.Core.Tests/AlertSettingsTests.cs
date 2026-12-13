using System;
using System.Linq;
using Xunit;

namespace AIMogulMods.Alerts.Core.Tests;

public class AlertSettingsTests
{
    [Fact]
    public void Only_the_six_urgent_alerts_pause_by_default()
    {
        var pausing = Enum.GetValues<AlertKind>().Where(k => AlertSettings.Default.ModeOf(k) == AlertMode.Pause);

        Assert.Equal(new[] { AlertKind.NoResearch, AlertKind.LowCash, AlertKind.ResearchFinished, AlertKind.TrainingFinished, AlertKind.BuyoutOffer, AlertKind.AppIncident }, pausing);
    }

    [Fact]
    public void Every_other_alert_notifies_by_default()
    {
        var notifying = Enum.GetValues<AlertKind>().Count(k => AlertSettings.Default.ModeOf(k) == AlertMode.Notify);

        Assert.Equal(10, notifying);
    }

    [Fact]
    public void The_cash_amount_is_off_and_three_months_is_the_limit_by_default()
    {
        Assert.Equal((0.0, 3.0), (AlertSettings.Default.CashBelow, AlertSettings.Default.MonthsBelow));
    }
}

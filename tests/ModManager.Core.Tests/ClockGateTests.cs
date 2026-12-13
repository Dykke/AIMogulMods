using System;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ClockGateTests
{
    private static readonly DateTime Day = new(2020, 3, 14);

    [Fact]
    public void The_first_day_fires()
    {
        Assert.True(new ClockGate().TryDaily(Day));
    }

    [Fact]
    public void The_same_day_twice_fires_once()
    {
        var gate = new ClockGate();
        gate.TryDaily(Day);

        Assert.False(gate.TryDaily(Day));
    }

    [Fact]
    public void The_same_day_at_another_hour_is_still_the_same_day()
    {
        var gate = new ClockGate();
        gate.TryDaily(Day);

        Assert.False(gate.TryDaily(Day.AddHours(7)));
    }

    [Fact]
    public void The_next_day_fires()
    {
        var gate = new ClockGate();
        gate.TryDaily(Day);

        Assert.True(gate.TryDaily(Day.AddDays(1)));
    }

    [Fact]
    public void An_earlier_day_fires_so_a_loaded_save_or_a_new_game_is_not_blocked()
    {
        var gate = new ClockGate();
        gate.TryDaily(Day);

        Assert.True(gate.TryDaily(Day.AddDays(-200)));
    }

    [Fact]
    public void After_an_earlier_day_fired_the_same_earlier_day_is_blocked_again()
    {
        var gate = new ClockGate();
        gate.TryDaily(Day);
        gate.TryDaily(Day.AddDays(-200));

        Assert.False(gate.TryDaily(Day.AddDays(-200)));
    }

    [Fact]
    public void Reset_lets_the_same_day_fire_again()
    {
        var gate = new ClockGate();
        gate.TryDaily(Day);
        gate.Reset();

        Assert.True(gate.TryDaily(Day));
    }

    [Fact]
    public void The_first_month_fires()
    {
        Assert.True(new ClockGate().TryMonthly(Day));
    }

    [Fact]
    public void Another_day_of_the_same_month_does_not_fire_the_month_again()
    {
        var gate = new ClockGate();
        gate.TryMonthly(Day);

        Assert.False(gate.TryMonthly(Day.AddDays(3)));
    }

    [Fact]
    public void The_next_month_fires()
    {
        var gate = new ClockGate();
        gate.TryMonthly(Day);

        Assert.True(gate.TryMonthly(Day.AddMonths(1)));
    }

    [Fact]
    public void The_same_month_of_the_next_year_fires()
    {
        var gate = new ClockGate();
        gate.TryMonthly(Day);

        Assert.True(gate.TryMonthly(Day.AddYears(1)));
    }

    [Fact]
    public void An_earlier_month_fires_so_a_loaded_save_or_a_new_game_is_not_blocked()
    {
        var gate = new ClockGate();
        gate.TryMonthly(Day);

        Assert.True(gate.TryMonthly(Day.AddMonths(-5)));
    }

    [Fact]
    public void Reset_lets_the_same_month_fire_again()
    {
        var gate = new ClockGate();
        gate.TryMonthly(Day);
        gate.Reset();

        Assert.True(gate.TryMonthly(Day));
    }

    [Fact]
    public void The_day_gate_and_the_month_gate_do_not_affect_each_other()
    {
        var gate = new ClockGate();
        gate.TryMonthly(Day);

        Assert.True(gate.TryDaily(Day));
    }
}

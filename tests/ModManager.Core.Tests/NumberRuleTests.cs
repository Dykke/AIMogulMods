using System;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class NumberRuleTests
{
    [Fact]
    public void A_value_inside_the_range_is_kept()
    {
        Assert.Equal(40, new NumberRule(0, 100).Normalize(40, 5));
    }

    [Fact]
    public void A_value_above_the_range_goes_to_the_top()
    {
        Assert.Equal(100, new NumberRule(0, 100).Normalize(1000, 5));
    }

    [Fact]
    public void A_value_below_the_range_goes_to_the_bottom()
    {
        Assert.Equal(0, new NumberRule(0, 100).Normalize(-3, 5));
    }

    [Fact]
    public void Not_a_number_gives_the_fallback()
    {
        Assert.Equal(5, new NumberRule(0, 100).Normalize(double.NaN, 5));
    }

    [Theory]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Infinity_gives_the_fallback(double raw)
    {
        Assert.Equal(5, new NumberRule(0, 100).Normalize(raw, 5));
    }

    [Fact]
    public void A_fallback_outside_the_range_is_pulled_into_it()
    {
        Assert.Equal(100, new NumberRule(0, 100).Normalize(double.NaN, 500));
    }

    [Fact]
    public void A_step_snaps_to_the_nearest_multiple_from_the_minimum()
    {
        Assert.Equal(15, new NumberRule(5, 100, 5).Normalize(16.4, 5));
    }

    [Fact]
    public void A_step_that_snaps_above_the_top_is_cut_to_the_top()
    {
        Assert.Equal(10, new NumberRule(0, 10, 4).Normalize(11, 0));
    }

    [Fact]
    public void No_step_keeps_the_fraction()
    {
        Assert.Equal(2.25, new NumberRule(0, 10).Normalize(2.25, 0));
    }

    [Fact]
    public void Floating_point_noise_is_rounded_away()
    {
        Assert.Equal(0.3, new NumberRule(0, 1, 0.1).Normalize(0.30000000000000004, 0));
    }

    [Fact]
    public void A_maximum_below_the_minimum_is_refused()
    {
        Assert.Throws<ArgumentException>(() => new NumberRule(10, 1));
    }

    [Fact]
    public void A_negative_step_is_refused()
    {
        Assert.Throws<ArgumentException>(() => new NumberRule(0, 10, -1));
    }

    [Fact]
    public void A_whole_number_rule_has_a_whole_minimum_and_step()
    {
        Assert.True(new NumberRule(0, 10, 1).IsWhole);
    }

    [Fact]
    public void A_rule_with_a_fractional_step_is_not_whole()
    {
        Assert.False(new NumberRule(0, 10, 0.5).IsWhole);
    }

    [Fact]
    public void A_setting_spec_normalizes_through_the_same_rule()
    {
        Assert.Equal(100.0, SettingSpec.Number("cap", "Cap", 0, 100, 1, 50).Normalize(1e9));
    }
}

using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModFormatTests
{
    [Fact]
    public void Money_has_a_dollar_sign_and_thousands_separators()
    {
        Assert.Equal("$1,235", ModFormat.Money(1234.56));
    }

    [Fact]
    public void Money_puts_the_minus_sign_before_the_dollar_sign()
    {
        Assert.Equal("-$1,235", ModFormat.Money(-1234.56));
    }

    [Fact]
    public void Money_of_zero_is_a_plain_zero()
    {
        Assert.Equal("$0", ModFormat.Money(0));
    }

    [Fact]
    public void A_tiny_negative_amount_does_not_show_a_minus_sign_on_zero()
    {
        Assert.Equal("$0", ModFormat.Money(-0.2));
    }

    [Fact]
    public void Money_that_is_not_a_number_is_a_dash()
    {
        Assert.Equal("-", ModFormat.Money(double.NaN));
    }

    [Fact]
    public void Count_has_thousands_separators_and_no_decimals()
    {
        Assert.Equal("1,234,567", ModFormat.Count(1234567.4));
    }

    [Fact]
    public void Count_that_is_infinite_is_a_dash()
    {
        Assert.Equal("-", ModFormat.Count(double.PositiveInfinity));
    }

    [Fact]
    public void One_day_is_singular()
    {
        Assert.Equal("1 day", ModFormat.Days(1));
    }

    [Fact]
    public void Zero_days_is_plural()
    {
        Assert.Equal("0 days", ModFormat.Days(0));
    }

    [Fact]
    public void Days_have_thousands_separators()
    {
        Assert.Equal("1,500 days", ModFormat.Days(1500));
    }

    [Fact]
    public void Percent_turns_a_fraction_into_a_whole_percent()
    {
        Assert.Equal("26%", ModFormat.Percent(0.256));
    }

    [Fact]
    public void Percent_goes_over_one_hundred_when_the_fraction_is_over_one()
    {
        Assert.Equal("150%", ModFormat.Percent(1.5));
    }

    [Fact]
    public void Percent_that_is_not_a_number_is_a_dash()
    {
        Assert.Equal("-", ModFormat.Percent(double.NaN));
    }

    [Fact]
    public void Number_keeps_the_asked_decimals()
    {
        Assert.Equal("1,234.57", ModFormat.Number(1234.5678, 2));
    }

    [Fact]
    public void Number_defaults_to_one_decimal()
    {
        Assert.Equal("4.0", ModFormat.Number(4));
    }
}

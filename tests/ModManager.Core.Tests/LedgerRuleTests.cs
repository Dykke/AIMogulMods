using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class LedgerRuleTests
{
    [Fact]
    public void A_normal_line_is_accepted()
    {
        Assert.Null(LedgerRule.Refusal(-10, "hello_fee"));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void An_amount_that_is_not_a_finite_number_is_refused(double amount)
    {
        Assert.NotNull(LedgerRule.Refusal(amount, "hello_fee"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void A_line_without_a_category_is_refused(string? category)
    {
        Assert.NotNull(LedgerRule.Refusal(5, category!));
    }

    [Fact]
    public void A_posted_line_needs_no_cash_change()
    {
        Assert.Equal(0, LedgerRule.CashToAdd(true, 100, 90, -10));
    }

    [Fact]
    public void A_failed_post_that_left_the_cash_alone_gets_the_cash_change()
    {
        Assert.Equal(-10, LedgerRule.CashToAdd(false, 100, 100, -10));
    }

    [Fact]
    public void A_failed_post_that_already_moved_the_cash_gets_nothing_more()
    {
        Assert.Equal(0, LedgerRule.CashToAdd(false, 100, 90, -10));
    }
}

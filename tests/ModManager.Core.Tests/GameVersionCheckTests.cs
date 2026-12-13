using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class GameVersionCheckTests
{
    [Fact]
    public void A_tested_version_has_no_warning() =>
        Assert.Null(GameVersionCheck.For("1.0.11"));

    [Fact]
    public void Spaces_around_the_version_are_ignored() =>
        Assert.Null(GameVersionCheck.For(" 1.0.11 "));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void A_version_that_cannot_be_read_has_no_warning(string? version) =>
        Assert.Null(GameVersionCheck.For(version));

    [Theory]
    [InlineData("1.0.12")]
    [InlineData("1.0.1")]
    [InlineData("1.0.110")]
    public void Any_other_version_is_warned_about(string version) =>
        Assert.NotNull(GameVersionCheck.For(version));

    [Fact]
    public void The_warning_names_the_game_version_and_the_tested_one() =>
        Assert.Equal(
            "AI Mogul 1.0.12 has not been tested with these mods (tested with 1.0.11). Mods stay on, but may not work right. Back up your saves and check for a newer release.",
            GameVersionCheck.For("1.0.12")!.Full);

    [Fact]
    public void The_short_warning_fits_under_a_menu_entry() =>
        Assert.Equal("Not tested with AI Mogul 1.0.12", GameVersionCheck.For("1.0.12")!.Short);
}

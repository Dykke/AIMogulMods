using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class AchievementPolicyTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void Policy_blocks_only_when_switch_on_and_mod_enabled(bool blockAchievements, bool isAnyModEnabled, bool expected)
    {
        Assert.Equal(expected, AchievementPolicy.ShouldBlock(blockAchievements, isAnyModEnabled, 0));
    }

    [Fact]
    public void Policy_blocks_for_an_unmanaged_plugin_when_no_managed_mod_is_on()
    {
        Assert.True(AchievementPolicy.ShouldBlock(true, false, 1));
    }

    [Fact]
    public void Policy_does_not_block_for_an_unmanaged_plugin_when_the_switch_is_off()
    {
        Assert.False(AchievementPolicy.ShouldBlock(false, false, 2));
    }
}

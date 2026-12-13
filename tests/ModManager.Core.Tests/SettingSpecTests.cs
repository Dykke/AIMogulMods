using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class SettingSpecTests
{
    private static readonly SettingSpec Cap = SettingSpec.Number("cap", "Cap", 0, 100, 5, 50);

    [Fact]
    public void Number_clamps_above_max()
    {
        Assert.Equal(100.0, Cap.Normalize(250.0));
    }

    [Fact]
    public void Number_clamps_below_min()
    {
        Assert.Equal(0.0, Cap.Normalize(-3.0));
    }

    [Fact]
    public void Number_snaps_to_step()
    {
        Assert.Equal(50.0, Cap.Normalize(52.0));
    }

    [Fact]
    public void Number_accepts_integer_input()
    {
        Assert.Equal(55.0, Cap.Normalize(55));
    }

    [Fact]
    public void Number_non_numeric_returns_default()
    {
        Assert.Equal(50.0, Cap.Normalize("abc"));
    }

    [Fact]
    public void Number_nan_returns_default()
    {
        Assert.Equal(50.0, Cap.Normalize(double.NaN));
    }

    [Fact]
    public void Toggle_non_bool_returns_default()
    {
        Assert.Equal(true, SettingSpec.Toggle("on", "On", true).Normalize("yes"));
    }

    [Fact]
    public void Toggle_keeps_bool()
    {
        Assert.Equal(false, SettingSpec.Toggle("on", "On", true).Normalize(false));
    }

    [Fact]
    public void Choice_unknown_option_returns_default()
    {
        Assert.Equal("a", SettingSpec.Choice("pick", "Pick", new[] { "a", "b" }, "a").Normalize("z"));
    }

    [Fact]
    public void Choice_known_option_kept()
    {
        Assert.Equal("b", SettingSpec.Choice("pick", "Pick", new[] { "a", "b" }, "a").Normalize("b"));
    }

    [Fact]
    public void Button_normalizes_to_null()
    {
        Assert.Null(SettingSpec.Button("go", "Go").Normalize("anything"));
    }
}

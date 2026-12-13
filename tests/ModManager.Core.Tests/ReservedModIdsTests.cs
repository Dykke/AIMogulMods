using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ReservedModIdsTests
{
    [Theory]
    [InlineData("gpufab")]
    [InlineData("alerts")]
    [InlineData("airival")]
    [InlineData("appstudio")]
    [InlineData("modmanager")]
    public void Reserved_id_from_another_assembly_is_refused(string id)
    {
        Assert.True(ReservedModIds.IsRefused(id, "SomeoneElse.Mod"));
    }

    [Theory]
    [InlineData("gpufab", "AIMogulMods.GpuFab")]
    [InlineData("alerts", "AIMogulMods.Alerts")]
    [InlineData("modmanager", "AIMogulMods.ModManager")]
    public void Reserved_id_from_our_assembly_is_allowed(string id, string assembly)
    {
        Assert.False(ReservedModIds.IsRefused(id, assembly));
    }

    [Fact]
    public void Other_id_from_another_assembly_is_allowed()
    {
        Assert.False(ReservedModIds.IsRefused("hellomod", "SomeoneElse.Mod"));
    }

    [Fact]
    public void Reserved_id_is_matched_without_case()
    {
        Assert.True(ReservedModIds.IsRefused("GpuFab", "SomeoneElse.Mod"));
    }

    [Fact]
    public void Assembly_that_only_starts_with_our_name_without_the_dot_is_refused()
    {
        Assert.True(ReservedModIds.IsRefused("alerts", "AIMogulModsEvil"));
    }

    [Fact]
    public void Empty_assembly_name_is_refused()
    {
        Assert.True(ReservedModIds.IsRefused("alerts", ""));
    }
}

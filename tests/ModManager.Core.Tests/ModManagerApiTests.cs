using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModManagerApiTests
{
    [Fact]
    public void Version_is_1_0_0()
    {
        Assert.Equal("1.0.0", ModManagerApi.Version);
    }
}

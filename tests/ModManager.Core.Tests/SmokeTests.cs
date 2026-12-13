using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class SmokeTests
{
    [Fact]
    public void Core_assembly_loads()
    {
        Assert.Equal("AIMogulMods.ModManager.Core", typeof(SettingKind).Assembly.GetName().Name);
    }
}

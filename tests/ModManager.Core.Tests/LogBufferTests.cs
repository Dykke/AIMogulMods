using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class LogBufferTests
{
    [Fact]
    public void LogBuffer_keeps_last_300()
    {
        var log = new LogBuffer();
        for (var i = 0; i < 305; i++) log.Add(LogLevel.Info, "test", $"line {i}");
        Assert.Equal(300, log.Lines.Count);
        Assert.Equal("line 5", log.Lines.First().Text);
        Assert.Equal("line 304", log.Lines.Last().Text);
    }

    [Fact]
    public void Added_event_fires_with_line()
    {
        var log = new LogBuffer();
        LogLine? seen = null;
        log.Added += line => seen = line;
        log.Add(LogLevel.Warn, "src", "careful");
        Assert.Equal(LogLevel.Warn, seen!.Level);
        Assert.Equal("src", seen.Source);
    }
}

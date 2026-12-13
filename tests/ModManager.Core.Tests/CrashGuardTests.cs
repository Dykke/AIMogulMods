using System.IO;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class CrashGuardTests
{
    [Fact]
    public void Clean_start_is_not_safe_mode()
    {
        using var dir = new TempDir();
        var start = new CrashGuard(dir.Path).Begin();
        Assert.False(start.IsSafeMode);
        Assert.Equal(0, start.CrashedStarts);
    }

    [Fact]
    public void One_crash_is_not_safe_mode()
    {
        using var dir = new TempDir();
        new CrashGuard(dir.Path).Begin();
        var start = new CrashGuard(dir.Path).Begin();
        Assert.False(start.IsSafeMode);
        Assert.Equal(1, start.CrashedStarts);
    }

    [Fact]
    public void Two_crashes_in_a_row_is_safe_mode()
    {
        using var dir = new TempDir();
        new CrashGuard(dir.Path).Begin();
        new CrashGuard(dir.Path).Begin();
        var start = new CrashGuard(dir.Path).Begin();
        Assert.True(start.IsSafeMode);
        Assert.Equal(2, start.CrashedStarts);
    }

    [Fact]
    public void Healthy_start_resets_count()
    {
        using var dir = new TempDir();
        new CrashGuard(dir.Path).Begin();
        var guard = new CrashGuard(dir.Path);
        guard.Begin();
        guard.MarkHealthy();
        var start = new CrashGuard(dir.Path).Begin();
        Assert.False(start.IsSafeMode);
        Assert.Equal(0, start.CrashedStarts);
    }

    [Fact]
    public void Clean_quit_resets_count()
    {
        using var dir = new TempDir();
        new CrashGuard(dir.Path).Begin();
        var guard = new CrashGuard(dir.Path);
        guard.Begin();
        guard.End();
        Assert.False(File.Exists(dir.File("running.marker")));
        Assert.Equal(0, new CrashGuard(dir.Path).Begin().CrashedStarts);
    }

    [Fact]
    public void Safe_mode_start_then_healthy_clears()
    {
        using var dir = new TempDir();
        new CrashGuard(dir.Path).Begin();
        new CrashGuard(dir.Path).Begin();
        var guard = new CrashGuard(dir.Path);
        Assert.True(guard.Begin().IsSafeMode);
        guard.MarkHealthy();
        Assert.False(new CrashGuard(dir.Path).Begin().IsSafeMode);
    }
}

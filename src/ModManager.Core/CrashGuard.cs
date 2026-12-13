using System;
using System.IO;

namespace AIMogulMods.ModManager.Core;

internal sealed class CrashGuard
{
    public const double HealthySeconds = 10;

    private readonly string _marker;
    private readonly string _count;
    private readonly int _limit;

    public CrashGuard(string dataDir, int limit = 2)
    {
        Directory.CreateDirectory(dataDir);
        _marker = Path.Combine(dataDir, "running.marker");
        _count = Path.Combine(dataDir, "crashes.txt");
        _limit = limit;
    }

    public CrashGuardStart Begin()
    {
        var crashed = File.Exists(_marker) ? ReadCount() + 1 : 0;
        File.WriteAllText(_count, crashed.ToString());
        File.WriteAllText(_marker, DateTime.Now.ToString("o"));
        return new CrashGuardStart(crashed >= _limit, crashed);
    }

    public void MarkHealthy()
    {
        File.Delete(_marker);
        File.Delete(_count);
    }

    public void End() => MarkHealthy();

    private int ReadCount()
    {
        if (!File.Exists(_count)) return 0;
        return int.TryParse(File.ReadAllText(_count).Trim(), out var count) && count >= 0 ? count : 0;
    }
}

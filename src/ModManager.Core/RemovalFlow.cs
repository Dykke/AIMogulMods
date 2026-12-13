using System;

namespace AIMogulMods.ModManager.Core;

internal sealed class RemovalFlow
{
    public static readonly TimeSpan Patience = TimeSpan.FromSeconds(60);

    public static readonly TimeSpan LoadPatience = TimeSpan.FromMinutes(5);

    private readonly IRemovalHost _host;
    private readonly Func<DateTime> _now;
    private DateTime _since;
    private string _firstPath = "";
    private bool _isSwitched;

    public RemovalFlow(IRemovalHost host, Func<DateTime> now)
    {
        _host = host;
        _now = now;
    }

    public RemovalStep Step { get; private set; }

    public string ModId { get; private set; } = "";

    public bool IsRemoving(string modId) => Step != RemovalStep.Idle && ModId == modId;

    public bool Start(string modId)
    {
        if (Step != RemovalStep.Idle) return false;
        ModId = modId;
        MoveTo(RemovalStep.Saving);
        _host.Save();
        return true;
    }

    public void Saved(string path)
    {
        if (Step == RemovalStep.Saving)
        {
            _firstPath = path;
            if (!_host.BackUp(path, ModId))
            {
                Stop("the backup failed, nothing was changed", false);
                return;
            }
            if (_host.IsOn(ModId))
            {
                _host.Switch(ModId, false);
                _isSwitched = true;
            }
            MoveTo(RemovalStep.Loading);
            _host.Load(path);
            return;
        }
        if (Step != RemovalStep.SavingClean) return;
        var modId = ModId;
        Reset();
        _host.Report(true, modId, path);
    }

    public bool ShouldClean(string loadedPath)
    {
        if (Step == RemovalStep.Idle) return false;
        var isFirst = IsSamePath(loadedPath, _firstPath);
        if (Step == RemovalStep.Loading && isFirst) return true;
        if (Step != RemovalStep.Loading && isFirst) return false;
        Stop("another game was loaded, nothing was saved", false);
        return false;
    }

    public void Cleaned(string problem)
    {
        if (Step != RemovalStep.Loading) return;
        if (!string.IsNullOrEmpty(problem))
        {
            Stop(problem, true);
            return;
        }
        MoveTo(RemovalStep.Cleaned);
    }

    public void SessionReady()
    {
        if (Step != RemovalStep.Cleaned) return;
        MoveTo(RemovalStep.SavingClean);
        _host.Save();
    }

    public void Tick()
    {
        var patience = Step == RemovalStep.Loading ? LoadPatience : Patience;
        if (Step == RemovalStep.Idle || _now() - _since <= patience) return;
        var isGameCleaned = Step is RemovalStep.Cleaned or RemovalStep.SavingClean;
        Stop($"the game did not answer within {patience.TotalSeconds:0} seconds", isGameCleaned);
    }

    private void Stop(string problem, bool isReload)
    {
        var modId = ModId;
        var firstPath = _firstPath;
        if (_isSwitched) _host.Switch(modId, true);
        Reset();
        if (isReload) _host.Load(firstPath);
        _host.Report(false, modId, problem);
    }

    private void MoveTo(RemovalStep step)
    {
        Step = step;
        _since = _now();
    }

    private void Reset()
    {
        Step = RemovalStep.Idle;
        ModId = "";
        _firstPath = "";
        _isSwitched = false;
    }

    private static bool IsSamePath(string a, string b) =>
        string.Equals(Normal(a), Normal(b), StringComparison.OrdinalIgnoreCase);

    private static string Normal(string path)
    {
        try
        {
            return System.IO.Path.GetFullPath(path);
        }
        catch (Exception)
        {
            return path;
        }
    }
}

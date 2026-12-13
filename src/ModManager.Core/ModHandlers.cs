using System;
using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal sealed class ModHandlers<THandler> where THandler : class
{
    private readonly Func<string, bool> _isRunning;
    private readonly Action<LogLevel, string> _log;
    private readonly List<(string ModId, THandler Handler)> _entries = new();
    private readonly HashSet<string> _failed = new(StringComparer.Ordinal);
    private readonly object _gate = new();

    public ModHandlers(Func<string, bool> isRunning, Action<LogLevel, string> log)
    {
        _isRunning = isRunning;
        _log = log;
    }

    public void Set(string modId, THandler handler)
    {
        lock (_gate)
        {
            var at = _entries.FindIndex(e => e.ModId == modId);
            if (at >= 0) _entries[at] = (modId, handler);
            else _entries.Add((modId, handler));
        }
    }

    public bool Has(string modId)
    {
        lock (_gate) return _entries.Exists(e => e.ModId == modId);
    }

    public void Each(string operation, Action<string, THandler> call) => Run(operation, call, false);

    public void EachRegistered(string operation, Action<string, THandler> call) => Run(operation, call, true);

    public void Only(string modId, string operation, Action<string, THandler> call) => Run(operation, call, true, modId);

    private void Run(string operation, Action<string, THandler> call, bool includeStopped, string? only = null)
    {
        List<(string ModId, THandler Handler)> snapshot;
        lock (_gate) snapshot = new List<(string, THandler)>(_entries);

        foreach (var (modId, handler) in snapshot)
        {
            if (only != null && modId != only) continue;
            if (!includeStopped && !_isRunning(modId)) continue;
            try
            {
                call(modId, handler);
            }
            catch (Exception e)
            {
                bool isFirst;
                lock (_gate) isFirst = _failed.Add(modId + "|" + operation);
                if (isFirst) _log(LogLevel.Error, $"{modId}: {operation} failed, later failures of it are not logged: {e}");
            }
        }
    }
}

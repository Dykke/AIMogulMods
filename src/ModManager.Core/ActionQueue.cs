using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal sealed class ActionQueue<TContext>
{
    public const int LimitPerMod = 500;

    private readonly Func<string, bool> _isRunning;
    private readonly Action<LogLevel, string> _log;
    private readonly List<(string ModId, Action<TContext> Action)> _pending = new();
    private readonly HashSet<string> _failed = new(StringComparer.Ordinal);
    private readonly HashSet<string> _overLimit = new(StringComparer.Ordinal);
    private readonly object _gate = new();

    public ActionQueue(Func<string, bool> isRunning, Action<LogLevel, string> log)
    {
        _isRunning = isRunning;
        _log = log;
    }

    public bool Enqueue(string modId, Action<TContext> action)
    {
        bool isFirstRefusal;
        lock (_gate)
        {
            if (_pending.Count(p => p.ModId == modId) < LimitPerMod)
            {
                _pending.Add((modId, action));
                return true;
            }
            isFirstRefusal = _overLimit.Add(modId);
        }
        if (isFirstRefusal) _log(LogLevel.Warn, $"{modId}: more than {LimitPerMod} game actions are waiting, new ones are refused until the next game day");
        return false;
    }

    public int Drain(TContext context)
    {
        List<(string ModId, Action<TContext> Action)> batch;
        lock (_gate)
        {
            batch = new List<(string, Action<TContext>)>(_pending);
            _pending.Clear();
            _overLimit.Clear();
        }

        var ran = 0;
        foreach (var group in batch.Where(b => !_isRunning(b.ModId)).GroupBy(b => b.ModId))
            _log(LogLevel.Warn, $"{group.Key}: {group.Count()} queued game action(s) dropped because the mod is switched off");

        foreach (var (modId, action) in batch)
        {
            if (!_isRunning(modId)) continue;
            try
            {
                action(context);
                ran++;
            }
            catch (Exception e)
            {
                bool isFirst;
                lock (_gate) isFirst = _failed.Add(modId);
                if (isFirst) _log(LogLevel.Error, $"{modId}: a queued game action failed, later failures of it are not logged: {e}");
            }
        }
        return ran;
    }

    public int Clear()
    {
        lock (_gate)
        {
            var count = _pending.Count;
            _pending.Clear();
            return count;
        }
    }
}

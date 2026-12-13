using System;
using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal sealed class LogBuffer
{
    private readonly int _capacity;
    private readonly LinkedList<LogLine> _lines = new();
    private readonly object _gate = new();

    public LogBuffer(int capacity = 300)
    {
        _capacity = capacity;
    }

    public event Action<LogLine>? Added;

    public IReadOnlyList<LogLine> Lines
    {
        get { lock (_gate) return new List<LogLine>(_lines); }
    }

    public void Add(LogLevel level, string source, string text)
    {
        var line = new LogLine(DateTime.Now, level, source, text);
        lock (_gate)
        {
            _lines.AddLast(line);
            while (_lines.Count > _capacity) _lines.RemoveFirst();
        }
        Added?.Invoke(line);
    }
}

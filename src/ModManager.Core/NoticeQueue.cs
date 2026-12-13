using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

public sealed class NoticeQueue
{
    public const int Limit = 50;

    private readonly Queue<ModNotice> _notices = new();
    private readonly object _gate = new();

    public static NoticeQueue Shared { get; } = new();

    public void Post(ModNotice notice)
    {
        lock (_gate)
        {
            _notices.Enqueue(notice);
            if (_notices.Count > Limit) _notices.Dequeue();
        }
    }

    public IReadOnlyList<ModNotice> Drain()
    {
        lock (_gate)
        {
            var drained = _notices.ToArray();
            _notices.Clear();
            return drained;
        }
    }
}

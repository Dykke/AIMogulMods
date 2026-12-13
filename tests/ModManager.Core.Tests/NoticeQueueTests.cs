using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class NoticeQueueTests
{
    private readonly NoticeQueue _queue = new();

    private static ModNotice Notice(string id) => new("kind", id, id);

    [Fact]
    public void Drain_returns_what_was_posted_in_order()
    {
        _queue.Post(Notice("a"));
        _queue.Post(Notice("b"));

        Assert.Equal(new[] { "a", "b" }, _queue.Drain().Select(n => n.Id));
    }

    [Fact]
    public void Drain_empties_the_queue()
    {
        _queue.Post(Notice("a"));
        _queue.Drain();

        Assert.Empty(_queue.Drain());
    }

    [Fact]
    public void The_oldest_notice_is_dropped_past_the_limit()
    {
        foreach (var i in Enumerable.Range(0, NoticeQueue.Limit + 1)) _queue.Post(Notice(i.ToString()));

        var kept = _queue.Drain();

        Assert.Equal((NoticeQueue.Limit, "1"), (kept.Count, kept[0].Id));
    }
}

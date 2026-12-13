using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ActionQueueTests
{
    private readonly HashSet<string> _running = new() { "one", "two" };
    private readonly List<(LogLevel Level, string Text)> _log = new();
    private readonly ActionQueue<List<string>> _queue;

    public ActionQueueTests()
    {
        _queue = new ActionQueue<List<string>>(_running.Contains, (level, text) => _log.Add((level, text)));
    }

    private List<string> Drain()
    {
        var seen = new List<string>();
        _queue.Drain(seen);
        return seen;
    }

    [Fact]
    public void Actions_run_in_the_order_they_were_queued_across_mods()
    {
        _queue.Enqueue("two", seen => seen.Add("a"));
        _queue.Enqueue("one", seen => seen.Add("b"));
        _queue.Enqueue("two", seen => seen.Add("c"));

        Assert.Equal(new[] { "a", "b", "c" }, Drain());
    }

    [Fact]
    public void An_action_gets_the_context_it_is_drained_with()
    {
        var context = new List<string>();
        List<string>? given = null;
        _queue.Enqueue("one", seen => given = seen);
        _queue.Drain(context);

        Assert.Same(context, given);
    }

    [Fact]
    public void Drain_empties_the_queue()
    {
        _queue.Enqueue("one", seen => seen.Add("a"));
        Drain();

        Assert.Empty(Drain());
    }

    [Fact]
    public void Drain_says_how_many_actions_ran()
    {
        _queue.Enqueue("one", _ => { });
        _queue.Enqueue("two", _ => { });

        Assert.Equal(2, _queue.Drain(new List<string>()));
    }

    [Fact]
    public void An_action_that_throws_does_not_drop_the_ones_after_it()
    {
        _queue.Enqueue("one", _ => throw new InvalidOperationException("boom"));
        _queue.Enqueue("two", seen => seen.Add("b"));
        _queue.Enqueue("one", seen => seen.Add("c"));

        Assert.Equal(new[] { "b", "c" }, Drain());
    }

    [Fact]
    public void A_failure_is_logged_with_the_mod_id()
    {
        _queue.Enqueue("one", _ => throw new InvalidOperationException("boom"));
        Drain();

        Assert.Contains(_log, line => line.Level == LogLevel.Error && line.Text.Contains("one") && line.Text.Contains("boom"));
    }

    [Fact]
    public void A_mods_failures_are_logged_once()
    {
        _queue.Enqueue("one", _ => throw new InvalidOperationException("boom"));
        _queue.Enqueue("one", _ => throw new InvalidOperationException("boom again"));
        Drain();
        _queue.Enqueue("one", _ => throw new InvalidOperationException("boom a third time"));
        Drain();

        Assert.Single(_log, line => line.Level == LogLevel.Error);
    }

    [Fact]
    public void Each_mods_failure_is_logged_on_its_own()
    {
        _queue.Enqueue("one", _ => throw new InvalidOperationException("boom"));
        _queue.Enqueue("two", _ => throw new InvalidOperationException("bang"));
        Drain();

        Assert.Equal(2, _log.Count(line => line.Level == LogLevel.Error));
    }

    [Fact]
    public void An_action_of_a_mod_that_is_switched_off_does_not_run()
    {
        _queue.Enqueue("one", seen => seen.Add("a"));
        _running.Remove("one");

        Assert.Empty(Drain());
    }

    [Fact]
    public void An_action_of_a_mod_that_is_switched_off_is_dropped_and_not_kept_for_later()
    {
        _queue.Enqueue("one", seen => seen.Add("a"));
        _running.Remove("one");
        Drain();
        _running.Add("one");

        Assert.Empty(Drain());
    }

    [Fact]
    public void Dropped_actions_are_logged_with_the_mod_id_and_how_many()
    {
        _queue.Enqueue("one", _ => { });
        _queue.Enqueue("one", _ => { });
        _running.Remove("one");
        Drain();

        Assert.Contains(_log, line => line.Level == LogLevel.Warn && line.Text.Contains("one") && line.Text.Contains("2"));
    }

    [Fact]
    public void An_action_queued_while_draining_waits_for_the_next_drain()
    {
        _queue.Enqueue("one", seen =>
        {
            seen.Add("a");
            _queue.Enqueue("one", later => later.Add("b"));
        });

        Assert.Equal(new[] { "a" }, Drain());
    }

    [Fact]
    public void An_action_queued_while_draining_runs_on_the_next_drain()
    {
        _queue.Enqueue("one", _ => _queue.Enqueue("one", later => later.Add("b")));
        Drain();

        Assert.Equal(new[] { "b" }, Drain());
    }

    [Fact]
    public void Clear_drops_what_is_waiting()
    {
        _queue.Enqueue("one", seen => seen.Add("a"));
        _queue.Clear();

        Assert.Empty(Drain());
    }

    [Fact]
    public void Clear_says_how_many_it_dropped()
    {
        _queue.Enqueue("one", _ => { });
        _queue.Enqueue("two", _ => { });

        Assert.Equal(2, _queue.Clear());
    }

    [Fact]
    public void Queueing_from_many_threads_keeps_every_action()
    {
        Parallel.For(0, 8, _ =>
        {
            for (var i = 0; i < 50; i++) _queue.Enqueue("one", seen => seen.Add("x"));
        });

        Assert.Equal(400, Drain().Count);
    }

    [Fact]
    public void Queueing_from_many_threads_keeps_each_threads_order()
    {
        Parallel.For(0, 4, thread =>
        {
            for (var i = 0; i < 25; i++)
            {
                var label = thread + ":" + i;
                _queue.Enqueue("one", seen => seen.Add(label));
            }
        });
        var seen = Drain();

        Assert.All(Enumerable.Range(0, 4), thread =>
            Assert.Equal(Enumerable.Range(0, 25).Select(i => thread + ":" + i), seen.Where(s => s.StartsWith(thread + ":"))));
    }

    [Fact]
    public void A_mod_may_queue_up_to_the_limit()
    {
        for (var i = 0; i < ActionQueue<List<string>>.LimitPerMod; i++) _queue.Enqueue("one", _ => { });

        Assert.Equal(ActionQueue<List<string>>.LimitPerMod, _queue.Drain(new List<string>()));
    }

    [Fact]
    public void An_action_over_the_limit_is_refused()
    {
        for (var i = 0; i < ActionQueue<List<string>>.LimitPerMod; i++) _queue.Enqueue("one", _ => { });

        Assert.False(_queue.Enqueue("one", _ => { }));
    }

    [Fact]
    public void The_limit_is_per_mod()
    {
        for (var i = 0; i < ActionQueue<List<string>>.LimitPerMod; i++) _queue.Enqueue("one", _ => { });

        Assert.True(_queue.Enqueue("two", _ => { }));
    }

    [Fact]
    public void Going_over_the_limit_is_logged_once()
    {
        for (var i = 0; i < ActionQueue<List<string>>.LimitPerMod + 5; i++) _queue.Enqueue("one", _ => { });

        Assert.Single(_log, line => line.Level == LogLevel.Warn);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModHandlersTests
{
    private readonly HashSet<string> _running = new() { "one", "two", "three" };
    private readonly List<(LogLevel Level, string Text)> _log = new();
    private readonly ModHandlers<Action<List<string>>> _handlers;

    public ModHandlersTests()
    {
        _handlers = new ModHandlers<Action<List<string>>>(_running.Contains, (level, text) => _log.Add((level, text)));
    }

    private List<string> Run(string operation = "daily")
    {
        var seen = new List<string>();
        _handlers.Each(operation, (_, handler) => handler(seen));
        return seen;
    }

    [Fact]
    public void Each_calls_every_running_mod_in_the_order_they_registered()
    {
        _handlers.Set("two", seen => seen.Add("two"));
        _handlers.Set("one", seen => seen.Add("one"));

        Assert.Equal(new[] { "two", "one" }, Run());
    }

    [Fact]
    public void Each_skips_a_mod_that_is_switched_off()
    {
        _handlers.Set("one", seen => seen.Add("one"));
        _handlers.Set("two", seen => seen.Add("two"));
        _running.Remove("one");

        Assert.Equal(new[] { "two" }, Run());
    }

    [Fact]
    public void A_mod_switched_back_on_is_called_again_and_keeps_its_handler()
    {
        _handlers.Set("one", seen => seen.Add("one"));
        _running.Remove("one");
        Run();
        _running.Add("one");

        Assert.Equal(new[] { "one" }, Run());
    }

    [Fact]
    public void Setting_a_second_handler_replaces_the_first()
    {
        _handlers.Set("one", seen => seen.Add("old"));
        _handlers.Set("one", seen => seen.Add("new"));

        Assert.Equal(new[] { "new" }, Run());
    }

    [Fact]
    public void Replacing_a_handler_keeps_the_mods_place_in_the_order()
    {
        _handlers.Set("one", seen => seen.Add("one"));
        _handlers.Set("two", seen => seen.Add("two"));
        _handlers.Set("one", seen => seen.Add("one again"));

        Assert.Equal(new[] { "one again", "two" }, Run());
    }

    [Fact]
    public void A_handler_that_throws_does_not_stop_the_next_mod()
    {
        _handlers.Set("one", _ => throw new InvalidOperationException("boom"));
        _handlers.Set("two", seen => seen.Add("two"));

        Assert.Equal(new[] { "two" }, Run());
    }

    [Fact]
    public void A_failure_is_logged_with_the_mod_id_and_the_operation()
    {
        _handlers.Set("one", _ => throw new InvalidOperationException("boom"));
        Run("monthly");

        Assert.Contains(_log, line => line.Level == LogLevel.Error && line.Text.Contains("one") && line.Text.Contains("monthly") && line.Text.Contains("boom"));
    }

    [Fact]
    public void The_same_failure_is_logged_once()
    {
        _handlers.Set("one", _ => throw new InvalidOperationException("boom"));
        Run();
        Run();
        Run();

        Assert.Single(_log);
    }

    [Fact]
    public void A_failure_in_another_operation_is_logged_on_its_own()
    {
        _handlers.Set("one", _ => throw new InvalidOperationException("boom"));
        Run("daily");
        Run("monthly");

        Assert.Equal(2, _log.Count);
    }

    [Fact]
    public void A_failure_of_another_mod_is_logged_on_its_own()
    {
        _handlers.Set("one", _ => throw new InvalidOperationException("boom"));
        _handlers.Set("two", _ => throw new InvalidOperationException("bang"));
        Run();

        Assert.Equal(2, _log.Count);
    }

    [Fact]
    public void A_mod_that_failed_is_still_called_the_next_time()
    {
        var calls = 0;
        _handlers.Set("one", _ => { calls++; throw new InvalidOperationException("boom"); });
        Run();
        Run();

        Assert.Equal(2, calls);
    }

    [Fact]
    public void A_handler_added_during_a_call_does_not_break_the_loop()
    {
        _handlers.Set("one", _ => _handlers.Set("three", seen => seen.Add("three")));
        _handlers.Set("two", seen => seen.Add("two"));

        Assert.Equal(new[] { "two" }, Run());
    }

    [Fact]
    public void EachRegistered_also_calls_a_mod_that_is_switched_off()
    {
        _handlers.Set("one", seen => seen.Add("one"));
        _running.Clear();
        var seen = new List<string>();
        _handlers.EachRegistered("delete", (_, handler) => handler(seen));

        Assert.Equal(new[] { "one" }, seen);
    }

    [Fact]
    public void EachRegistered_isolates_a_failure_too()
    {
        _handlers.Set("one", _ => throw new InvalidOperationException("boom"));
        _handlers.Set("two", seen => seen.Add("two"));
        var seen = new List<string>();
        _handlers.EachRegistered("delete", (_, handler) => handler(seen));

        Assert.Equal(new[] { "two" }, seen);
    }

    [Fact]
    public void Has_tells_whether_a_mod_registered()
    {
        _handlers.Set("one", _ => { });

        Assert.Equal(new[] { true, false }, new[] { "one", "two" }.Select(_handlers.Has));
    }
}

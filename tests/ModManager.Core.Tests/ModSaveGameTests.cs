using System;
using System.Collections.Generic;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModSaveGameTests
{
    private readonly HashSet<string> _off = new();
    private readonly List<string> _calls = new();
    private readonly List<(LogLevel Level, string Text)> _log = new();
    private readonly ModSaveGame<string> _game;

    public ModSaveGameTests() => _game = new ModSaveGame<string>(id => !_off.Contains(id), (level, text) => _log.Add((level, text)));

    private sealed class Spy : IModSaveBinding<string>
    {
        private readonly List<string> _calls;

        public Spy(List<string> calls) => _calls = calls;

        public bool IsBroken { get; set; }

        public void Save(string savePath, string context) => _calls.Add($"save {savePath} {context}");

        public void Load(string savePath, string context)
        {
            if (IsBroken) throw new InvalidOperationException("broken");
            _calls.Add($"load {savePath} {context}");
        }

        public void Reset(string context) => _calls.Add($"reset {context}");

        public void Remove(string savePath) => _calls.Add($"remove {savePath}");
    }

    [Fact]
    public void A_removal_resets_only_that_mod()
    {
        _game.Add("a", new Spy(_calls));
        _game.Add("b", new Spy(new List<string>()));

        _game.Reset("a", "sim");

        Assert.Equal(new[] { "reset sim" }, _calls);
    }

    [Fact]
    public void A_removal_resets_a_switched_off_mod()
    {
        _game.Add("a", new Spy(_calls));
        _off.Add("a");

        _game.Reset("a", "sim");

        Assert.Equal(new[] { "reset sim" }, _calls);
    }

    [Fact]
    public void A_mod_with_a_binding_has_save_data()
    {
        _game.Add("a", new Spy(_calls));

        Assert.True(_game.Has("a"));
    }

    [Fact]
    public void A_mod_with_no_binding_has_no_save_data() =>
        Assert.False(_game.Has("a"));

    [Fact]
    public void A_load_reaches_a_switched_off_mod()
    {
        _game.Add("a", new Spy(_calls));
        _off.Add("a");

        _game.Load("x", "sim");

        Assert.Equal(new[] { "load x sim" }, _calls);
    }

    [Fact]
    public void A_new_game_reaches_a_switched_off_mod()
    {
        _game.Add("a", new Spy(_calls));
        _off.Add("a");

        _game.NewGame("sim");

        Assert.Equal(new[] { "reset sim" }, _calls);
    }

    [Fact]
    public void A_switched_off_mod_writes_nothing_on_a_save()
    {
        _game.Add("a", new Spy(_calls));
        _off.Add("a");

        _game.Save("save", "x", "sim");

        Assert.Empty(_calls);
    }

    [Fact]
    public void A_running_mod_writes_on_a_save()
    {
        _game.Add("a", new Spy(_calls));

        _game.Save("save", "x", "sim");

        Assert.Equal(new[] { "save x sim" }, _calls);
    }

    [Fact]
    public void A_deleted_save_reaches_a_switched_off_mod()
    {
        _game.Add("a", new Spy(_calls));
        _off.Add("a");

        _game.Delete("x");

        Assert.Equal(new[] { "remove x" }, _calls);
    }

    [Fact]
    public void A_mod_first_added_during_a_loaded_game_is_given_that_save()
    {
        _game.Load("x", "sim");

        _game.Add("a", new Spy(_calls));

        Assert.Equal(new[] { "load x sim" }, _calls);
    }

    [Fact]
    public void A_mod_first_added_during_a_new_game_starts_fresh()
    {
        _game.Load("x", "old sim");
        _game.NewGame("sim");

        _game.Add("a", new Spy(_calls));

        Assert.Equal(new[] { "reset sim" }, _calls);
    }

    [Fact]
    public void A_mod_added_before_any_game_is_given_nothing()
    {
        _game.Add("a", new Spy(_calls));

        Assert.Empty(_calls);
    }

    [Fact]
    public void A_mod_that_registers_again_keeps_what_it_holds()
    {
        _game.Add("a", new Spy(_calls));
        _game.Load("x", "sim");
        _calls.Clear();

        _game.Add("a", new Spy(_calls));

        Assert.Empty(_calls);
    }

    [Fact]
    public void A_mod_that_fails_when_given_the_open_game_is_logged()
    {
        _game.Load("x", "sim");

        _game.Add("a", new Spy(_calls) { IsBroken = true });

        Assert.Contains(_log, line => line.Level == LogLevel.Error && line.Text.StartsWith("a:"));
    }
}

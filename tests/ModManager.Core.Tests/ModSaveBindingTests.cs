using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModSaveBindingTests
{
    private readonly List<(LogLevel Level, string Text)> _log = new();
    private readonly ModSaveFile<CounterData> _file = new("hellomod", 1, data => data.Counter < 0 ? "negative" : null);
    private CounterData? _captured = new() { Version = 1, Counter = 5 };
    private readonly List<CounterData?> _applied = new();
    private readonly ModSaveBinding<CounterData, string> _binding;

    public ModSaveBindingTests()
    {
        _binding = new ModSaveBinding<CounterData, string>("hellomod", _file, _ => _captured, (_, data) => _applied.Add(data), (level, text) => _log.Add((level, text)));
    }

    private static string SaveIn(TempDir dir) => dir.File("game__a.save");

    [Fact]
    public void Save_writes_the_captured_data_next_to_the_save()
    {
        using var dir = new TempDir();
        _binding.Save(SaveIn(dir), "sim");

        Assert.Equal(5, _file.Read(SaveIn(dir)).Data!.Counter);
    }

    [Fact]
    public void Save_passes_the_context_to_capture()
    {
        using var dir = new TempDir();
        string? seen = null;
        var binding = new ModSaveBinding<CounterData, string>("hellomod", _file, context => { seen = context; return null; }, (_, _) => { }, (_, _) => { });
        binding.Save(SaveIn(dir), "the sim");

        Assert.Equal("the sim", seen);
    }

    [Fact]
    public void Save_of_nothing_removes_the_old_file()
    {
        using var dir = new TempDir();
        _binding.Save(SaveIn(dir), "sim");
        _captured = null;
        _binding.Save(SaveIn(dir), "sim");

        Assert.False(File.Exists(_file.PathFor(SaveIn(dir))));
    }

    [Fact]
    public void Save_of_nothing_with_no_file_does_nothing()
    {
        using var dir = new TempDir();
        _captured = null;
        _binding.Save(SaveIn(dir), "sim");

        Assert.Empty(Directory.GetFiles(dir.Path));
    }

    [Fact]
    public void Save_of_data_with_the_wrong_version_throws_so_the_mod_is_told()
    {
        using var dir = new TempDir();
        _captured = new CounterData { Version = 9 };

        Assert.Throws<System.InvalidOperationException>(() => _binding.Save(SaveIn(dir), "sim"));
    }

    [Fact]
    public void Save_over_a_blocked_file_logs_a_warning()
    {
        using var dir = new TempDir();
        _binding.Save(SaveIn(dir), "sim");
        using (new FileStream(_file.PathFor(SaveIn(dir)), FileMode.Open, FileAccess.Read, FileShare.None)) _file.Read(SaveIn(dir));
        _binding.Save(SaveIn(dir), "sim");

        Assert.Contains(_log, line => line.Level == LogLevel.Warn && line.Text.Contains("hellomod"));
    }

    [Fact]
    public void Load_gives_the_data_to_apply()
    {
        using var dir = new TempDir();
        _binding.Save(SaveIn(dir), "sim");
        _binding.Load(SaveIn(dir), "sim");

        Assert.Equal(5, _applied.Single()!.Counter);
    }

    [Fact]
    public void Load_with_no_file_applies_nothing_so_the_mod_starts_fresh()
    {
        using var dir = new TempDir();
        _binding.Load(SaveIn(dir), "sim");

        Assert.Null(_applied.Single());
    }

    [Fact]
    public void Load_of_a_damaged_file_applies_nothing()
    {
        using var dir = new TempDir();
        File.WriteAllText(_file.PathFor(SaveIn(dir)), "{ nope");
        _binding.Load(SaveIn(dir), "sim");

        Assert.Null(_applied.Single());
    }

    [Fact]
    public void Load_of_a_damaged_file_logs_a_warning_with_the_mod_id_and_the_reason()
    {
        using var dir = new TempDir();
        File.WriteAllText(_file.PathFor(SaveIn(dir)), "{ nope");
        _binding.Load(SaveIn(dir), "sim");

        Assert.Contains(_log, line => line.Level == LogLevel.Warn && line.Text.Contains("hellomod") && line.Text.Contains("could not be read"));
    }

    [Fact]
    public void Load_of_a_file_the_check_refuses_applies_nothing()
    {
        using var dir = new TempDir();
        File.WriteAllText(_file.PathFor(SaveIn(dir)), "{\"version\":1,\"counter\":-3}");
        _binding.Load(SaveIn(dir), "sim");

        Assert.Null(_applied.Single());
    }

    [Fact]
    public void A_new_game_applies_nothing_so_the_mod_starts_fresh()
    {
        using var dir = new TempDir();
        _binding.Save(SaveIn(dir), "sim");
        _binding.Load(SaveIn(dir), "sim");
        _binding.Reset("new sim");

        Assert.Null(_applied.Last());
    }

    [Fact]
    public void A_new_game_passes_the_context_to_apply()
    {
        string? seen = null;
        var binding = new ModSaveBinding<CounterData, string>("hellomod", _file, _ => null, (context, _) => seen = context, (_, _) => { });
        binding.Reset("new sim");

        Assert.Equal("new sim", seen);
    }

    [Fact]
    public void Remove_deletes_the_mods_files_of_that_save()
    {
        using var dir = new TempDir();
        _binding.Save(SaveIn(dir), "sim");
        _binding.Remove(SaveIn(dir));

        Assert.Empty(Directory.GetFiles(dir.Path));
    }

    [Fact]
    public void Remove_logs_how_many_files_went()
    {
        using var dir = new TempDir();
        _binding.Save(SaveIn(dir), "sim");
        _binding.Remove(SaveIn(dir));

        Assert.Contains(_log, line => line.Level == LogLevel.Info && line.Text.Contains("hellomod") && line.Text.Contains("1"));
    }
}

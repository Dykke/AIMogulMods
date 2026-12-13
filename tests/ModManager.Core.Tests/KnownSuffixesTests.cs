using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class KnownSuffixesTests
{
    private readonly List<(LogLevel Level, string Text)> _log = new();

    private KnownSuffixes Open(TempDir dir) => new(dir.Path, (level, text) => _log.Add((level, text)));

    private static string KnownFile(TempDir dir) => Path.Combine(dir.Path, "save-suffixes.known");

    private static string SaveIn(TempDir dir) => dir.File("game__a.save");

    [Fact]
    public void A_new_folder_knows_no_suffix()
    {
        using var dir = new TempDir();

        Assert.Empty(Open(dir).Suffixes);
    }

    [Fact]
    public void Adding_a_new_suffix_says_so()
    {
        using var dir = new TempDir();

        Assert.True(Open(dir).Add(".hellomod"));
    }

    [Fact]
    public void Adding_a_known_suffix_again_says_no()
    {
        using var dir = new TempDir();
        var known = Open(dir);
        known.Add(".hellomod");

        Assert.False(known.Add(".hellomod"));
    }

    [Fact]
    public void Suffixes_are_kept_for_the_next_session()
    {
        using var dir = new TempDir();
        Open(dir).Add(".hellomod");

        Assert.Equal(new[] { ".hellomod" }, Open(dir).Suffixes);
    }

    [Fact]
    public void Adding_a_suffix_that_is_not_allowed_is_refused()
    {
        using var dir = new TempDir();

        Assert.Throws<ArgumentException>(() => Open(dir).Add(".bak"));
    }

    [Fact]
    public void Adding_past_the_limit_is_refused()
    {
        using var dir = new TempDir();
        var known = Open(dir);
        for (var i = 0; i < KnownSuffixes.MaxCount; i++) known.Add(".mod" + i);

        Assert.Throws<InvalidOperationException>(() => known.Add(".onetoomany"));
    }

    [Fact]
    public void Removing_for_a_save_deletes_the_file_of_a_known_suffix_the_mod_never_registered_this_session()
    {
        using var dir = new TempDir();
        Open(dir).Add(".hellomod");
        File.WriteAllText(SaveIn(dir) + ".hellomod", "{}");
        Open(dir).RemoveFor(SaveIn(dir));

        Assert.False(File.Exists(SaveIn(dir) + ".hellomod"));
    }

    [Fact]
    public void Removing_for_a_save_deletes_the_temp_and_set_aside_copies()
    {
        using var dir = new TempDir();
        var known = Open(dir);
        known.Add(".hellomod");
        File.WriteAllText(SaveIn(dir) + ".hellomod.tmp", "{}");
        File.WriteAllText(SaveIn(dir) + ".hellomod.bad-20261211101010", "{}");

        Assert.Equal(2, known.RemoveFor(SaveIn(dir)));
    }

    [Fact]
    public void Removing_for_a_save_adds_up_the_files_of_every_known_suffix()
    {
        using var dir = new TempDir();
        var known = Open(dir);
        known.Add(".one");
        known.Add(".two");
        File.WriteAllText(SaveIn(dir) + ".one", "{}");
        File.WriteAllText(SaveIn(dir) + ".two", "{}");

        Assert.Equal(2, known.RemoveFor(SaveIn(dir)));
    }

    [Fact]
    public void Removing_for_a_save_leaves_every_file_that_is_not_exactly_a_known_suffix()
    {
        using var dir = new TempDir();
        var known = Open(dir);
        known.Add(".hellomod");
        File.WriteAllText(SaveIn(dir) + ".hellomod2", "{}");
        File.WriteAllText(SaveIn(dir) + ".other", "{}");
        File.WriteAllText(SaveIn(dir), "the save");
        File.WriteAllText(SaveIn(dir) + ".summary.json", "{}");
        File.WriteAllText(dir.File("game__b.save.hellomod"), "{}");
        known.RemoveFor(SaveIn(dir));

        Assert.Equal(5, Directory.GetFiles(dir.Path).Count(f => !f.EndsWith(".known", StringComparison.Ordinal)));
    }

    [Fact]
    public void Removing_for_a_save_with_no_known_suffix_deletes_nothing()
    {
        using var dir = new TempDir();
        File.WriteAllText(SaveIn(dir) + ".hellomod", "{}");

        Assert.Equal(0, Open(dir).RemoveFor(SaveIn(dir)));
    }

    [Fact]
    public void An_oversized_list_is_skipped_and_logged()
    {
        using var dir = new TempDir();
        File.WriteAllText(KnownFile(dir), "{\"version\":1,\"suffixes\":[\"" + new string('x', (int)KnownSuffixes.MaxBytes) + "\"]}");

        Assert.Empty(Open(dir).Suffixes);
    }

    [Fact]
    public void An_oversized_list_logs_a_warning()
    {
        using var dir = new TempDir();
        File.WriteAllText(KnownFile(dir), "{\"version\":1,\"suffixes\":[\"" + new string('x', (int)KnownSuffixes.MaxBytes) + "\"]}");
        Open(dir);

        Assert.Contains(_log, line => line.Level == LogLevel.Warn && line.Text.Contains("over the limit"));
    }

    [Fact]
    public void A_damaged_list_is_skipped_and_logged()
    {
        using var dir = new TempDir();
        File.WriteAllText(KnownFile(dir), "{\"version\":1,\"suffixes\":[");
        var known = Open(dir);

        Assert.Empty(known.Suffixes);
    }

    [Fact]
    public void A_damaged_list_does_not_stop_a_new_suffix_being_kept()
    {
        using var dir = new TempDir();
        File.WriteAllText(KnownFile(dir), "{\"version\":1,\"suffixes\":[");
        Open(dir).Add(".hellomod");

        Assert.Equal(new[] { ".hellomod" }, Open(dir).Suffixes);
    }

    [Fact]
    public void Entries_that_are_not_allowed_suffixes_are_skipped_and_the_rest_are_kept()
    {
        using var dir = new TempDir();
        File.WriteAllText(KnownFile(dir), "{\"version\":1,\"suffixes\":[\".ok\",\".bak\",\"../x\",\"\",\".fine\"]}");

        Assert.Equal(new[] { ".fine", ".ok" }, Open(dir).Suffixes.OrderBy(s => s));
    }

    [Fact]
    public void A_list_with_too_many_entries_is_refused_whole()
    {
        using var dir = new TempDir();
        var entries = string.Join(",", Enumerable.Range(0, KnownSuffixes.MaxCount + 1).Select(i => $"\".m{i}\""));
        File.WriteAllText(KnownFile(dir), "{\"version\":1,\"suffixes\":[" + entries + "]}");

        Assert.Empty(Open(dir).Suffixes);
    }

    [Fact]
    public void A_list_with_the_wrong_types_is_skipped()
    {
        using var dir = new TempDir();
        File.WriteAllText(KnownFile(dir), "{\"version\":1,\"suffixes\":[1,2,3]}");

        Assert.Empty(Open(dir).Suffixes);
    }

    [Fact]
    public void A_list_from_a_newer_version_is_skipped()
    {
        using var dir = new TempDir();
        File.WriteAllText(KnownFile(dir), "{\"version\":9,\"suffixes\":[\".ok\"]}");

        Assert.Empty(Open(dir).Suffixes);
    }

    [Fact]
    public void A_list_that_cannot_be_opened_is_not_written_over()
    {
        using var dir = new TempDir();
        Open(dir).Add(".first");
        using (new FileStream(KnownFile(dir), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var known = Open(dir);
            known.Add(".second");
        }

        Assert.Equal(new[] { ".first" }, Open(dir).Suffixes);
    }
}

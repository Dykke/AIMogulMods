using System;
using System.IO;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModSaveFileTests
{
    private static string? RejectNegative(CounterData data) => data.Counter < 0 ? "the counter is below zero" : null;

    private static ModSaveFile<CounterData> FileOf(Func<CounterData, string?>? check = null, Func<CounterData, CounterData>? upgrade = null, long maxBytes = ModSaveFile<CounterData>.DefaultMaxBytes) =>
        new("hellomod", 2, check ?? RejectNegative, upgrade, maxBytes: maxBytes);

    private static string SaveIn(TempDir dir) => dir.File("game__a.save");

    private static void PlaceRaw(TempDir dir, string json) => File.WriteAllText(SaveIn(dir) + ".hellomod", json);

    [Fact]
    public void Suffix_defaults_to_a_dot_and_the_mod_id()
    {
        Assert.Equal(".hellomod", FileOf().Suffix);
    }

    [Fact]
    public void Suffix_can_be_chosen_by_the_mod()
    {
        var file = new ModSaveFile<CounterData>("hellomod", 2, RejectNegative, suffix: ".hello-data");
        Assert.Equal(".hello-data", file.Suffix);
    }

    [Fact]
    public void Path_is_the_save_path_plus_the_suffix()
    {
        Assert.Equal("a/b.save.hellomod", FileOf().PathFor("a/b.save"));
    }

    [Theory]
    [InlineData("hello")]
    [InlineData(".")]
    [InlineData(".Hello")]
    [InlineData(".a/b")]
    [InlineData(".a.b")]
    [InlineData(".bak")]
    [InlineData(".tmp")]
    [InlineData(".json")]
    [InlineData(".damaged_1")]
    [InlineData(".aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    public void A_suffix_that_could_hit_a_game_file_or_leave_the_folder_is_refused(string suffix)
    {
        Assert.Throws<ArgumentException>(() => new ModSaveFile<CounterData>("hellomod", 2, RejectNegative, suffix: suffix));
    }

    [Fact]
    public void A_version_below_one_is_refused()
    {
        Assert.Throws<ArgumentException>(() => new ModSaveFile<CounterData>("hellomod", 0, RejectNegative));
    }

    [Fact]
    public void Written_data_reads_back()
    {
        using var dir = new TempDir();
        var file = FileOf();
        file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 7, Label = "x" });

        var read = file.Read(SaveIn(dir));

        Assert.Equal(7, read.Data!.Counter);
    }

    [Fact]
    public void Write_leaves_no_temp_file()
    {
        using var dir = new TempDir();
        FileOf().Write(SaveIn(dir), new CounterData { Version = 2 });

        Assert.Empty(Directory.GetFiles(dir.Path, "*.tmp"));
    }

    [Fact]
    public void Write_replaces_an_older_file()
    {
        using var dir = new TempDir();
        var file = FileOf();
        file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 1 });
        file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 2 });

        Assert.Equal(2, file.Read(SaveIn(dir)).Data!.Counter);
    }

    [Fact]
    public void Write_refuses_data_larger_than_the_limit()
    {
        using var dir = new TempDir();
        var file = FileOf(maxBytes: 50);

        Assert.Throws<InvalidOperationException>(() => file.Write(SaveIn(dir), new CounterData { Version = 2, Label = new string('x', 200) }));
    }

    [Fact]
    public void Write_that_is_refused_leaves_the_old_file_alone()
    {
        using var dir = new TempDir();
        var file = FileOf(maxBytes: 120);
        file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 5 });
        try { file.Write(SaveIn(dir), new CounterData { Version = 2, Label = new string('x', 200) }); } catch (InvalidOperationException) { }

        Assert.Equal(5, file.Read(SaveIn(dir)).Data!.Counter);
    }

    [Fact]
    public void Write_refuses_data_that_is_not_the_current_version()
    {
        using var dir = new TempDir();

        Assert.Throws<InvalidOperationException>(() => FileOf().Write(SaveIn(dir), new CounterData { Version = 1 }));
    }

    [Fact]
    public void Missing_file_gives_no_problem()
    {
        using var dir = new TempDir();

        Assert.Null(FileOf().Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void Missing_file_gives_no_data()
    {
        using var dir = new TempDir();

        Assert.Null(FileOf().Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void An_older_version_goes_through_the_upgrade_step()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":1,\"counter\":3}");
        var file = FileOf(upgrade: old => new CounterData { Version = 2, Counter = old.Counter * 10 });

        Assert.Equal(30, file.Read(SaveIn(dir)).Data!.Counter);
    }

    [Fact]
    public void A_current_version_skips_the_upgrade_step()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":3}");
        var file = FileOf(upgrade: old => new CounterData { Version = 2, Counter = -1 });

        Assert.Equal(3, file.Read(SaveIn(dir)).Data!.Counter);
    }

    [Fact]
    public void An_upgrade_step_that_throws_is_a_problem_not_an_exception()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":1,\"counter\":3}");
        var file = FileOf(upgrade: _ => throw new InvalidOperationException("no way"));

        Assert.Contains("no way", file.Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void A_file_from_a_newer_version_is_skipped_with_a_reason()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":3,\"counter\":3}");

        Assert.Contains("newer", FileOf().Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void A_file_without_a_version_is_skipped_with_a_reason()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"counter\":3}");

        Assert.Contains("no version", FileOf().Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void A_truncated_file_gives_no_data()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":");

        Assert.Null(FileOf().Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void A_truncated_file_gives_a_reason()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":");

        Assert.Contains("could not be read", FileOf().Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void A_damaged_file_is_set_aside_so_the_next_save_does_not_overwrite_it()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "not json at all");
        FileOf().Read(SaveIn(dir));

        Assert.Single(Directory.GetFiles(dir.Path, "*.hellomod.bad-*"));
    }

    [Fact]
    public void A_damaged_file_no_longer_sits_at_its_path()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "not json at all");
        FileOf().Read(SaveIn(dir));

        Assert.False(File.Exists(SaveIn(dir) + ".hellomod"));
    }

    [Fact]
    public void A_wrong_type_is_skipped_with_a_reason()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":\"many\"}");

        Assert.Contains("could not be read", FileOf().Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void A_number_too_big_for_its_type_is_skipped()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":99999999999999999999}");

        Assert.Null(FileOf().Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void A_json_array_instead_of_an_object_is_skipped()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "[1,2,3]");

        Assert.Null(FileOf().Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void Deeply_nested_json_is_skipped()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"label\":" + new string('[', 5000) + new string(']', 5000) + "}");

        Assert.Null(FileOf().Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void An_oversized_file_is_skipped_with_the_limit_in_the_reason()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":1,\"label\":\"" + new string('x', 500) + "\"}");

        Assert.Contains("over the limit of 200 bytes", FileOf(maxBytes: 200).Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void An_oversized_file_gives_no_data()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":1,\"label\":\"" + new string('x', 500) + "\"}");

        Assert.Null(FileOf(maxBytes: 200).Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void An_oversized_file_is_set_aside()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":1,\"label\":\"" + new string('x', 500) + "\"}");
        FileOf(maxBytes: 200).Read(SaveIn(dir));

        Assert.Single(Directory.GetFiles(dir.Path, "*.hellomod.bad-*"));
    }

    [Fact]
    public void A_file_exactly_at_the_limit_is_read()
    {
        using var dir = new TempDir();
        const string json = "{\"version\":2,\"counter\":1}";
        PlaceRaw(dir, json);

        Assert.Equal(1, FileOf(maxBytes: json.Length).Read(SaveIn(dir)).Data!.Counter);
    }

    [Fact]
    public void A_value_the_check_rejects_gives_no_data()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":-5}");

        Assert.Null(FileOf().Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void A_value_the_check_rejects_gives_the_checks_reason()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":-5}");

        Assert.Contains("the counter is below zero", FileOf().Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void A_check_that_throws_is_a_problem_not_an_exception()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":2,\"counter\":1}");
        var file = FileOf(check: _ => throw new InvalidOperationException("check broke"));

        Assert.Contains("check broke", file.Read(SaveIn(dir)).Problem);
    }

    [Fact]
    public void The_check_also_runs_on_upgraded_data()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "{\"version\":1,\"counter\":3}");
        var file = FileOf(upgrade: old => new CounterData { Version = 2, Counter = -old.Counter });

        Assert.Null(file.Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void A_null_json_document_is_skipped()
    {
        using var dir = new TempDir();
        PlaceRaw(dir, "null");

        Assert.Null(FileOf().Read(SaveIn(dir)).Data);
    }

    [Fact]
    public void A_file_that_cannot_be_opened_is_reported_as_blocked()
    {
        using var dir = new TempDir();
        var file = FileOf();
        file.Write(SaveIn(dir), new CounterData { Version = 2 });
        using var hold = new FileStream(file.PathFor(SaveIn(dir)), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.True(file.Read(SaveIn(dir)).IsBlocked);
    }

    [Fact]
    public void A_blocked_file_is_not_written_over()
    {
        using var dir = new TempDir();
        var file = FileOf();
        file.Write(SaveIn(dir), new CounterData { Version = 2 });
        using (new FileStream(file.PathFor(SaveIn(dir)), FileMode.Open, FileAccess.Read, FileShare.None)) file.Read(SaveIn(dir));

        Assert.False(file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 9 }));
    }

    [Fact]
    public void A_blocked_file_keeps_its_old_content()
    {
        using var dir = new TempDir();
        var file = FileOf();
        file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 4 });
        using (new FileStream(file.PathFor(SaveIn(dir)), FileMode.Open, FileAccess.Read, FileShare.None)) file.Read(SaveIn(dir));
        file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 9 });

        Assert.Equal(4, file.Read(SaveIn(dir)).Data!.Counter);
    }

    [Fact]
    public void Remove_deletes_the_file_its_temp_and_its_set_aside_copies()
    {
        using var dir = new TempDir();
        var path = SaveIn(dir) + ".hellomod";
        File.WriteAllText(path, "{}");
        File.WriteAllText(path + ".tmp", "{}");
        File.WriteAllText(path + ".bad-20261211101010", "{}");

        Assert.Equal(3, FileOf().Remove(SaveIn(dir)));
    }

    [Fact]
    public void Remove_leaves_the_files_of_other_mods_and_other_saves()
    {
        using var dir = new TempDir();
        File.WriteAllText(SaveIn(dir) + ".hellomod", "{}");
        File.WriteAllText(SaveIn(dir) + ".hellomod2", "{}");
        File.WriteAllText(SaveIn(dir) + ".other", "{}");
        File.WriteAllText(dir.File("game__b.save.hellomod"), "{}");
        FileOf().Remove(SaveIn(dir));

        Assert.Equal(3, Directory.GetFiles(dir.Path).Length);
    }

    [Fact]
    public void Clear_deletes_the_file()
    {
        using var dir = new TempDir();
        var file = FileOf();
        file.Write(SaveIn(dir), new CounterData { Version = 2 });
        file.Clear(SaveIn(dir));

        Assert.False(File.Exists(file.PathFor(SaveIn(dir))));
    }

    [Fact]
    public void Clear_with_no_file_is_fine()
    {
        using var dir = new TempDir();

        Assert.True(FileOf().Clear(SaveIn(dir)));
    }

    [Fact]
    public void Clear_leaves_a_blocked_file_alone()
    {
        using var dir = new TempDir();
        var file = FileOf();
        file.Write(SaveIn(dir), new CounterData { Version = 2, Counter = 4 });
        using (new FileStream(file.PathFor(SaveIn(dir)), FileMode.Open, FileAccess.Read, FileShare.None)) file.Read(SaveIn(dir));

        Assert.False(file.Clear(SaveIn(dir)));
    }

    [Fact]
    public void Remove_in_a_missing_folder_removes_nothing()
    {
        Assert.Equal(0, FileOf().Remove(Path.Combine(Path.GetTempPath(), "aimm-no-such-folder", "x.save")));
    }

    [Fact]
    public void Two_mods_on_one_save_read_each_its_own_file()
    {
        using var dir = new TempDir();
        var first = new ModSaveFile<CounterData>("one", 1, _ => null);
        var second = new ModSaveFile<CounterData>("two", 1, _ => null);
        first.Write(SaveIn(dir), new CounterData { Version = 1, Counter = 1 });
        second.Write(SaveIn(dir), new CounterData { Version = 1, Counter = 2 });

        Assert.Equal(new[] { 1, 2 }, new[] { first, second }.Select(f => f.Read(SaveIn(dir)).Data!.Counter));
    }
}

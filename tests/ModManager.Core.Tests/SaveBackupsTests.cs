using System;
using System.IO;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public sealed class SaveBackupsTests : IDisposable
{
    private const string Run = "20261204_154120_bc0063";
    private const string Auto = Run + "__auto.json";

    private readonly TempDir _dir = new();
    private readonly string _saves;
    private readonly SaveBackups _backups;
    private DateTime _now = new(2026, 12, 12, 14, 0, 0);

    public SaveBackupsTests()
    {
        _saves = _dir.File("Saves");
        Directory.CreateDirectory(_saves);
        _backups = new SaveBackups(_dir.File("backups"), (_, _) => { }, () => _now);
    }

    public void Dispose() => _dir.Dispose();

    private string Save(string name, string content = "save", string? extension = null)
    {
        var path = Path.Combine(_saves, name);
        File.WriteAllText(path, content);
        if (extension != null) File.WriteAllText(path + extension, "data");
        return path;
    }

    private string SaveWithSummary(string name, string content = "save")
    {
        var path = Save(name, content);
        File.WriteAllText(path + ".summary.json", """{"gameId":"x","kind":"auto","savedAt":"2026-12-10 16:46:04","company":"龙|Chronos Labs","date":"2025-05-22"}""");
        return path;
    }

    private string PlayOn(string path, string content)
    {
        File.WriteAllText(path, content);
        _now = _now.AddMinutes(20);
        File.SetLastWriteTimeUtc(path, _now.ToUniversalTime());
        return path;
    }

    private string[] Saves() => Directory.GetFiles(_saves).Select(Path.GetFileName).OrderBy(n => n, StringComparer.Ordinal).ToArray()!;

    [Fact]
    public void A_run_no_mod_has_touched_is_kept_before_mods()
    {
        var path = Save(Auto);

        Assert.True(_backups.BackUpBeforeMods(path));
        Assert.True(_backups.List().Single().IsBeforeMods);
    }

    [Theory]
    [InlineData(".mods")]
    [InlineData(".gpufab")]
    public void A_run_a_mod_has_touched_gets_no_before_copy(string extension)
    {
        Save(Run + "__manual_20261201_000000.json", extension: extension);

        Assert.False(_backups.BackUpBeforeMods(Save(Auto)));
    }

    [Fact]
    public void The_before_copy_is_made_once_for_a_run()
    {
        var path = Save(Auto);
        _backups.BackUpBeforeMods(path);
        PlayOn(path, "later");

        Assert.False(_backups.BackUpBeforeMods(path));
    }

    [Fact]
    public void Only_the_last_three_rolling_copies_are_kept()
    {
        var path = Save(Auto);
        foreach (var turn in new[] { "one", "two", "three", "four", "five" })
        {
            PlayOn(path, turn);
            _backups.BackUpRolling(path);
        }

        Assert.Equal(3, _backups.List().Count);
    }

    [Fact]
    public void A_before_copy_outlives_the_rolling_copies()
    {
        var path = Save(Auto);
        _backups.BackUpBeforeMods(path);
        foreach (var turn in new[] { "one", "two", "three", "four" })
        {
            PlayOn(path, turn);
            _backups.BackUpRolling(path);
        }

        Assert.Single(_backups.List(), entry => entry.IsBeforeMods);
    }

    [Fact]
    public void The_copy_before_a_removal_holds_the_save_and_its_mod_files()
    {
        _backups.BackUpBeforeRemoval(Save(Auto, extension: ".gpufab"), "GPU Fab");

        Assert.True(File.Exists(Path.Combine(_backups.List().Single().Folder, Auto + ".gpufab")));
    }

    [Fact]
    public void The_copy_before_a_removal_names_the_mod() =>
        Assert.Equal("GPU Fab", BackedUpBeforeRemoval().RemovedMod);

    [Fact]
    public void A_rolling_copy_names_no_removed_mod()
    {
        _backups.BackUpRolling(Save(Auto));

        Assert.Equal("", _backups.List().Single().RemovedMod);
    }

    [Fact]
    public void The_copy_before_a_removal_outlives_the_rolling_copies()
    {
        var path = Save(Auto);
        _backups.BackUpBeforeRemoval(path, "GPU Fab");
        foreach (var turn in new[] { "one", "two", "three", "four" })
        {
            PlayOn(path, turn);
            _backups.BackUpRolling(path);
        }

        Assert.Single(_backups.List(), entry => entry.RemovedMod == "GPU Fab");
    }

    [Fact]
    public void The_copy_before_a_removal_does_not_count_as_a_recent_rolling_copy()
    {
        var path = Save(Auto);
        _backups.BackUpBeforeRemoval(path, "GPU Fab");
        File.WriteAllText(path, "later");

        Assert.True(_backups.BackUpIfDue(path));
    }

    [Fact]
    public void A_save_already_in_a_rolling_copy_is_still_copied_before_a_removal()
    {
        var path = Save(Auto);
        _backups.BackUpRolling(path);

        Assert.True(_backups.BackUpBeforeRemoval(path, "GPU Fab"));
    }

    [Fact]
    public void A_missing_save_is_not_copied_before_a_removal() =>
        Assert.False(_backups.BackUpBeforeRemoval(Path.Combine(_saves, Auto), "GPU Fab"));

    private SaveBackup BackedUpBeforeRemoval()
    {
        _backups.BackUpBeforeRemoval(Save(Auto), "GPU Fab");
        return _backups.List().Single();
    }

    [Fact]
    public void A_save_already_kept_is_not_copied_again()
    {
        var path = Save(Auto);
        _backups.BackUpRolling(path);
        _now = _now.AddMinutes(20);

        Assert.False(_backups.BackUpRolling(path));
    }

    [Fact]
    public void A_load_right_after_the_before_copy_makes_no_second_copy()
    {
        var path = Save(Auto);
        _backups.BackUpBeforeMods(path);

        Assert.False(_backups.BackUpRolling(path));
    }

    [Fact]
    public void A_later_save_is_copied_once_twenty_minutes_have_passed()
    {
        var path = Save(Auto);
        _backups.BackUpRolling(path);
        PlayOn(path, "later");

        Assert.True(_backups.BackUpIfDue(path));
    }

    [Fact]
    public void A_save_within_twenty_minutes_is_not_copied()
    {
        var path = Save(Auto);
        _backups.BackUpRolling(path);
        _now = _now.AddMinutes(19);
        File.WriteAllText(path, "a longer save");

        Assert.False(_backups.BackUpIfDue(path));
    }

    [Fact]
    public void The_newest_save_is_the_one_copied_while_the_next_is_still_to_be_written()
    {
        var older = Save(Run + "__manual_20261201_000000.json", "newest on disk");

        _backups.BackUpIfDue(Path.Combine(_saves, Auto));

        Assert.Equal(Path.GetFileName(older), _backups.List().Single().SaveName);
    }

    [Fact]
    public void A_copy_says_the_company_and_the_game_date()
    {
        _backups.BackUpRolling(SaveWithSummary(Auto));

        var entry = _backups.List().Single();
        Assert.Equal(("Chronos Labs", "2025-05-22"), (entry.Company, entry.GameDate));
    }

    [Fact]
    public void A_copy_says_when_its_run_was_started()
    {
        _backups.BackUpRolling(Save(Auto));

        Assert.Equal(new DateTime(2026, 12, 4, 15, 41, 20), _backups.List().Single().RunStarted);
    }

    [Fact]
    public void A_run_whose_name_holds_no_date_has_no_start()
    {
        _backups.BackUpRolling(Save("mine__auto.json"));

        Assert.Null(_backups.List().Single().RunStarted);
    }

    [Fact]
    public void A_copy_of_a_save_with_a_broken_summary_is_still_listed()
    {
        var path = Save(Auto, extension: ".summary.json");

        _backups.BackUpRolling(path);

        Assert.Equal(Run, _backups.List().Single().RunId);
    }

    [Theory]
    [InlineData(Run + "__auto.json.summary.json")]
    [InlineData(Run + "__auto.json.recovery")]
    [InlineData("settings.json")]
    public void A_file_that_is_not_a_save_is_not_copied(string name) =>
        Assert.False(_backups.BackUpRolling(Save(name)));

    [Fact]
    public void A_missing_save_is_not_copied() =>
        Assert.False(_backups.BackUpRolling(Path.Combine(_saves, Auto)));

    [Fact]
    public void Restore_adds_a_manual_save_with_the_mod_data_and_overwrites_nothing()
    {
        var path = SaveWithSummary(Auto, "good");
        File.WriteAllText(path + ".gpufab", "fab");
        _backups.BackUpRolling(path);
        PlayOn(path, "broken");

        var restored = _backups.Restore(_backups.List().Single());

        Assert.Equal(("good", "fab", "broken"), (File.ReadAllText(restored!), File.ReadAllText(restored + ".gpufab"), File.ReadAllText(path)));
        Assert.StartsWith(Run + "__manual_", Path.GetFileName(restored));
    }

    [Fact]
    public void A_restored_save_is_listed_as_the_newest_manual_one()
    {
        _backups.BackUpRolling(SaveWithSummary(Auto));

        var restored = _backups.Restore(_backups.List().Single());

        var summary = File.ReadAllText(restored + ".summary.json");
        Assert.Contains("\"savedAt\":\"2026-12-12 14:00:00\"", summary);
        Assert.Contains("\"kind\":\"manual\"", summary);
    }

    [Fact]
    public void Restoring_twice_in_the_same_second_makes_two_saves()
    {
        _backups.BackUpRolling(Save(Auto));
        var entry = _backups.List().Single();

        _backups.Restore(entry);
        _backups.Restore(entry);

        Assert.Equal(3, Saves().Length);
    }

    [Fact]
    public void A_restore_never_takes_the_name_of_a_save_that_is_there()
    {
        _backups.BackUpRolling(Save(Auto));
        Save(Run + "__manual_20261212_140000.json", "mine");

        var restored = _backups.Restore(_backups.List().Single());

        Assert.Equal(Run + "__manual_20261212_140000_2.json", Path.GetFileName(restored));
    }

    [Fact]
    public void Deleting_a_runs_copies_leaves_the_other_runs()
    {
        _backups.BackUpRolling(Save(Auto));
        _backups.BackUpRolling(Save("20261205_122848_4fe6df__auto.json"));

        _backups.Delete(Run);

        Assert.Equal("20261205_122848_4fe6df", _backups.List().Single().RunId);
    }

    [Theory]
    [InlineData("..")]
    [InlineData(".")]
    [InlineData("")]
    [InlineData("../Saves")]
    public void Delete_refuses_a_name_that_is_not_a_run(string name)
    {
        _backups.BackUpRolling(Save(Auto));

        Assert.False(_backups.Delete(name));
    }

    [Fact]
    public void A_copy_that_cannot_be_read_is_left_out_of_the_list()
    {
        _backups.BackUpRolling(Save(Auto));
        File.WriteAllText(Path.Combine(_backups.List().Single().Folder, "backup.json"), "{");

        Assert.Empty(_backups.List());
    }

    [Fact]
    public void The_newest_save_of_a_run_is_found()
    {
        var older = Save(Run + "__manual_20261201_000000.json");
        File.SetLastWriteTimeUtc(older, new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc));
        var newer = Save(Auto);
        Save("20261205_122848_4fe6df__auto.json");

        Assert.Equal(newer, SaveBackups.NewestSave(older));
    }
}

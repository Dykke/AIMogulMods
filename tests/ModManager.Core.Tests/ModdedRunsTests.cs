using System;
using System.IO;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModdedRunsTests
{
    private const string RunA = "20261204_154120_bc0063";
    private const string RunB = "20261205_122848_4fe6df";
    private static readonly DateTime Now = new(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);

    private static string Touch(TempDir dir, string name)
    {
        var path = dir.File(name);
        File.WriteAllText(path, "x");
        return path;
    }

    [Fact]
    public void Game_id_is_the_part_before_the_double_underscore()
    {
        Assert.Equal(RunA, ModdedRuns.GameIdOf(@"C:\Saves\" + RunA + "__manual_20261205_081337.json"));
    }

    [Fact]
    public void Game_id_of_a_name_without_separator_is_the_name_without_extension()
    {
        Assert.Equal("odd", ModdedRuns.GameIdOf(@"C:\Saves\odd.json"));
    }

    [Fact]
    public void Sidecar_sits_next_to_the_save_with_the_mods_extension()
    {
        Assert.Equal(@"C:\Saves\a__auto.json.mods", ModdedRuns.SidecarPath(@"C:\Saves\a__auto.json"));
    }

    [Fact]
    public void Save_with_a_mod_running_is_tagged()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        ModdedRuns.Write(save, new[] { "gpufab 0.1.0" }, Now);

        Assert.True(ModdedRuns.IsModded(save));
    }

    [Fact]
    public void Save_with_a_mod_running_reports_it_was_tagged()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        Assert.True(ModdedRuns.Write(save, new[] { "gpufab 0.1.0" }, Now));
    }

    [Fact]
    public void Save_with_no_mod_in_a_plain_run_is_not_tagged()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        ModdedRuns.Write(save, Array.Empty<string>(), Now);

        Assert.False(ModdedRuns.IsModded(save));
    }

    [Fact]
    public void Save_with_no_mod_in_a_modded_run_stays_tagged()
    {
        using var dir = new TempDir();
        Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(dir.File(RunA + "__auto.json"), new[] { "gpufab 0.1.0" }, Now);
        var later = Touch(dir, RunA + "__manual_20261205_081337.json");

        ModdedRuns.Write(later, Array.Empty<string>(), Now);

        Assert.True(ModdedRuns.IsModded(later));
    }

    [Fact]
    public void A_modded_run_does_not_tag_another_run()
    {
        using var dir = new TempDir();
        Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(dir.File(RunA + "__auto.json"), new[] { "gpufab 0.1.0" }, Now);
        var other = Touch(dir, RunB + "__auto.json");

        ModdedRuns.Write(other, Array.Empty<string>(), Now);

        Assert.False(ModdedRuns.IsModded(other));
    }

    [Fact]
    public void Sidecar_lists_the_running_mods()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        ModdedRuns.Write(save, new[] { "gpufab 0.1.0", "other 1.2.0" }, Now);

        Assert.Equal(new[] { "gpufab 0.1.0", "other 1.2.0" }, ModdedRuns.ModsOf(save));
    }

    [Fact]
    public void Sidecar_of_a_plain_save_lists_no_mods()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        Assert.Empty(ModdedRuns.ModsOf(save));
    }

    [Fact]
    public void Unreadable_sidecar_still_counts_as_modded()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        File.WriteAllText(ModdedRuns.SidecarPath(save), "{ not json");

        Assert.True(ModdedRuns.IsModded(save));
    }

    [Fact]
    public void Unreadable_sidecar_lists_no_mods()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        File.WriteAllText(ModdedRuns.SidecarPath(save), "{ not json");

        Assert.Empty(ModdedRuns.ModsOf(save));
    }

    [Fact]
    public void Write_replaces_the_sidecar_of_the_same_save()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(save, new[] { "gpufab 0.1.0" }, Now);

        ModdedRuns.Write(save, new[] { "other 1.2.0" }, Now);

        Assert.Equal(new[] { "other 1.2.0" }, ModdedRuns.ModsOf(save));
    }

    [Fact]
    public void Remove_deletes_the_sidecar()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(save, new[] { "gpufab 0.1.0" }, Now);

        ModdedRuns.Remove(save);

        Assert.False(ModdedRuns.IsModded(save));
    }

    [Fact]
    public void Remove_without_a_sidecar_returns_zero()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        Assert.Equal(0, ModdedRuns.Remove(save));
    }

    [Fact]
    public void Label_is_added_before_the_company_name()
    {
        Assert.Equal("[Modded] Komya AI", ModdedLabel.Apply("Komya AI"));
    }

    [Fact]
    public void Label_is_added_to_each_language_of_a_bilingual_name()
    {
        Assert.Equal("[Modded] 科米亚|[Modded] Komya AI", ModdedLabel.Apply("科米亚|Komya AI"));
    }

    [Fact]
    public void Label_is_not_added_twice()
    {
        Assert.Equal("[Modded] Komya AI", ModdedLabel.Apply("[Modded] Komya AI"));
    }

    [Fact]
    public void Label_leaves_an_empty_name_alone()
    {
        Assert.Equal("", ModdedLabel.Apply(""));
    }

    [Fact]
    public void Label_leaves_a_null_name_alone()
    {
        Assert.Null(ModdedLabel.Apply(null));
    }

    [Fact]
    public void A_save_with_no_sidecar_misses_no_mods()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        Assert.Empty(ModdedRuns.MissingMods(save, new[] { "gpufab" }));
    }

    [Fact]
    public void A_run_whose_mods_all_run_misses_none()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(save, new[] { "gpufab 0.1.0" }, Now);

        Assert.Empty(ModdedRuns.MissingMods(save, new[] { "gpufab" }));
    }

    [Fact]
    public void A_mod_that_is_off_is_missing()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(save, new[] { "gpufab 0.1.0", "other 1.2.0" }, Now);

        Assert.Equal(new[] { "other" }, ModdedRuns.MissingMods(save, new[] { "gpufab" }));
    }

    [Fact]
    public void An_unreadable_sidecar_misses_no_mods()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        File.WriteAllText(ModdedRuns.SidecarPath(save), "{ not json");

        Assert.Empty(ModdedRuns.MissingMods(save, Array.Empty<string>()));
    }

    [Fact]
    public void A_run_saved_with_no_mod_running_misses_none()
    {
        using var dir = new TempDir();
        var earlier = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(earlier, new[] { "gpufab 0.1.0" }, Now);
        var later = Touch(dir, RunA + "__manual_20261205_081337.json");
        ModdedRuns.Write(later, Array.Empty<string>(), Now);

        Assert.Empty(ModdedRuns.MissingMods(later, Array.Empty<string>()));
    }

    [Fact]
    public void Label_names_one_mod()
    {
        Assert.Equal("[Modded: GPU Fab] Komya AI", ModdedLabel.Apply("Komya AI", new[] { "GPU Fab" }));
    }

    [Fact]
    public void Label_names_two_mods()
    {
        Assert.Equal("[Modded: GPU Fab, Cheats] Komya AI", ModdedLabel.Apply("Komya AI", new[] { "GPU Fab", "Cheats" }));
    }

    [Fact]
    public void Label_counts_mods_beyond_two()
    {
        Assert.Equal("[Modded: GPU Fab, Cheats, +2] Komya AI", ModdedLabel.Apply("Komya AI", new[] { "GPU Fab", "Cheats", "Speed", "Maps" }));
    }

    [Fact]
    public void Label_without_mod_names_is_plain()
    {
        Assert.Equal("[Modded] Komya AI", ModdedLabel.Apply("Komya AI", Array.Empty<string>()));
    }

    [Fact]
    public void Label_names_replace_an_older_label()
    {
        Assert.Equal("[Modded: Cheats] Komya AI", ModdedLabel.Apply("[Modded: GPU Fab] Komya AI", new[] { "Cheats" }));
    }

    [Fact]
    public void Label_with_names_is_not_added_twice()
    {
        Assert.Equal("[Modded: GPU Fab] Komya AI", ModdedLabel.Apply("[Modded: GPU Fab] Komya AI", new[] { "GPU Fab" }));
    }

    [Fact]
    public void Label_names_go_on_each_language_of_a_bilingual_name()
    {
        Assert.Equal("[Modded: GPU Fab] 科米亚|[Modded: GPU Fab] Komya AI", ModdedLabel.Apply("科米亚|Komya AI", new[] { "GPU Fab" }));
    }

    [Fact]
    public void Mod_ids_of_a_save_drop_the_versions()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(save, new[] { "gpufab 0.1.0", "other 1.2.0" }, Now);

        Assert.Equal(new[] { "gpufab", "other" }, ModdedRuns.ModIdsOf(save));
    }

    [Fact]
    public void A_run_with_no_tagged_save_shows_no_label()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");

        Assert.Null(ModdedRuns.LabelIds(save, new[] { save }));
    }

    [Fact]
    public void A_tagged_save_shows_its_own_mods()
    {
        using var dir = new TempDir();
        var save = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(save, new[] { "gpufab 0.1.0" }, Now);

        Assert.Equal(new[] { "gpufab" }, ModdedRuns.LabelIds(save, new[] { save }));
    }

    [Fact]
    public void An_untagged_save_in_a_modded_run_shows_the_run_mods()
    {
        using var dir = new TempDir();
        var tagged = Touch(dir, RunA + "__auto.json");
        var copy = Touch(dir, RunA + "__manual_20261208_235900.json");
        ModdedRuns.Write(tagged, new[] { "gpufab 0.1.0" }, Now);

        Assert.Equal(new[] { "gpufab" }, ModdedRuns.LabelIds(copy, new[] { tagged, copy }));
    }

    [Fact]
    public void An_untagged_save_shows_the_mods_of_the_newest_tagged_save()
    {
        using var dir = new TempDir();
        var older = Touch(dir, RunA + "__manual_20261205_081337.json");
        var newer = Touch(dir, RunA + "__auto.json");
        var copy = Touch(dir, RunA + "__manual_20261208_235900.json");
        ModdedRuns.Write(older, new[] { "other 1.0.0" }, Now);
        ModdedRuns.Write(newer, new[] { "gpufab 0.1.0" }, Now);
        File.SetLastWriteTimeUtc(ModdedRuns.SidecarPath(older), Now.AddDays(-1));
        File.SetLastWriteTimeUtc(ModdedRuns.SidecarPath(newer), Now);

        Assert.Equal(new[] { "gpufab" }, ModdedRuns.LabelIds(copy, new[] { older, newer, copy }));
    }

    [Fact]
    public void A_tagged_save_keeps_its_own_mods_when_another_is_newer()
    {
        using var dir = new TempDir();
        var older = Touch(dir, RunA + "__manual_20261205_081337.json");
        var newer = Touch(dir, RunA + "__auto.json");
        ModdedRuns.Write(older, new[] { "other 1.0.0" }, Now);
        ModdedRuns.Write(newer, new[] { "gpufab 0.1.0" }, Now);
        File.SetLastWriteTimeUtc(ModdedRuns.SidecarPath(older), Now.AddDays(-1));
        File.SetLastWriteTimeUtc(ModdedRuns.SidecarPath(newer), Now);

        Assert.Equal(new[] { "other" }, ModdedRuns.LabelIds(older, new[] { older, newer }));
    }
}

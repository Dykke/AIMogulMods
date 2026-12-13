using System.IO;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class SettingsStoreTests
{
    private static readonly SettingSpec Cap = SettingSpec.Number("cap", "Cap", 0, 100, 1, 50);
    private static readonly SettingSpec On = SettingSpec.Toggle("on", "On", true);
    private static readonly SettingSpec Pick = SettingSpec.Choice("pick", "Pick", new[] { "a", "b" }, "a");

    [Fact]
    public void Missing_file_gives_defaults()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path);
        store.Load();
        Assert.Equal(50.0, store.Get("mod", Cap));
    }

    [Fact]
    public void Set_then_reload_round_trips()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path);
        store.Load();
        store.Set("mod", "cap", 70.0);
        store.Set("mod", "on", false);
        store.Set("mod", "pick", "b");
        store.Save();

        var again = new SettingsStore(dir.Path);
        again.Load();
        Assert.Equal(70.0, again.Get("mod", Cap));
        Assert.Equal(false, again.Get("mod", On));
        Assert.Equal("b", again.Get("mod", Pick));
    }

    [Fact]
    public void Corrupt_file_is_kept_and_defaults_used()
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.File("settings.json"), "{not json");
        var store = new SettingsStore(dir.Path);
        store.Load();
        Assert.Single(Directory.GetFiles(dir.Path, "settings.json.bad-*"));
        Assert.Equal(50.0, store.Get("mod", Cap));
    }

    [Fact]
    public void Out_of_range_saved_value_is_clamped()
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.File("settings.json"), "{\"values\":{\"mod\":{\"cap\":999}}}");
        var store = new SettingsStore(dir.Path);
        store.Load();
        Assert.Equal(100.0, store.Get("mod", Cap));
    }

    [Fact]
    public void Wrong_type_saved_value_gives_default()
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.File("settings.json"), "{\"values\":{\"mod\":{\"on\":\"yes\"}}}");
        var store = new SettingsStore(dir.Path);
        store.Load();
        Assert.Equal(true, store.Get("mod", On));
    }

    [Fact]
    public void ResetMod_removes_only_that_mod()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path);
        store.Load();
        store.Set("one", "cap", 10.0);
        store.Set("two", "cap", 20.0);
        store.ResetMod("one");
        Assert.Equal(50.0, store.Get("one", Cap));
        Assert.Equal(20.0, store.Get("two", Cap));
    }

    [Fact]
    public void Mod_switches_round_trip()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path);
        store.Load();
        Assert.True(store.IsModEnabled("mod"));
        store.SetModEnabled("mod", false);
        store.DisableAll = true;
        store.Save();

        var again = new SettingsStore(dir.Path);
        again.Load();
        Assert.False(again.IsModEnabled("mod"));
        Assert.True(again.DisableAll);
    }

    [Fact]
    public void BlockAchievements_defaults_off()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path);
        store.Load();
        Assert.False(store.BlockAchievements);
    }

    [Fact]
    public void Save_leaves_no_temp_file()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path);
        store.Load();
        store.Set("mod", "cap", 1.0);
        store.Save();
        Assert.Equal(new[] { dir.File("settings.json") }, Directory.GetFiles(dir.Path));
    }

    [Fact]
    public void Backing_up_saves_is_on_until_it_is_switched_off()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path);
        store.Load();

        Assert.True(store.BackUpSaves);
    }

    [Fact]
    public void Switching_backups_off_is_remembered()
    {
        using var dir = new TempDir();
        var store = new SettingsStore(dir.Path) { BackUpSaves = false };
        store.Save();

        var again = new SettingsStore(dir.Path);
        again.Load();

        Assert.False(again.BackUpSaves);
    }
}

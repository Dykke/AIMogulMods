using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class HotkeyMapTests
{
    [Fact]
    public void Manager_defaults_match_spec()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        Assert.Equal("NumpadDivide", map.KeyFor(HotkeyMap.ManagerId));
        Assert.Equal("Numpad0", map.KeyFor(HotkeyMap.ConfigsId));
        Assert.Equal("NumpadMultiply", map.KeyFor(HotkeyMap.ConsoleId));
    }

    [Fact]
    public void Register_uses_mod_prefixed_id()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Register("fab", new HotkeySpec("open", "Open fab", "F7"));
        Assert.Equal("F7", map.KeyFor("fab.open"));
    }

    [Fact]
    public void Bind_persists_across_reload()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Bind(HotkeyMap.ManagerId, "F9");
        map.Save();

        var again = new HotkeyMap(dir.Path);
        again.Load();
        Assert.Equal("F9", again.KeyFor(HotkeyMap.ManagerId));
    }

    [Fact]
    public void Saved_binding_survives_later_register()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Register("fab", new HotkeySpec("open", "Open fab", "F7"));
        map.Bind("fab.open", "F8");
        map.Save();

        var again = new HotkeyMap(dir.Path);
        again.Load();
        again.Register("fab", new HotkeySpec("open", "Open fab", "F7"));
        Assert.Equal("F8", again.KeyFor("fab.open"));
    }

    [Fact]
    public void Conflicts_lists_other_ids_on_same_key()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Register("fab", new HotkeySpec("open", "Open fab", "NumpadDivide"));
        Assert.Equal(new[] { "fab.open" }, map.Conflicts(HotkeyMap.ManagerId));
        Assert.Equal(new[] { HotkeyMap.ManagerId, "fab.open" }, map.IdsFor("NumpadDivide"));
    }

    [Fact]
    public void ResetAll_restores_defaults()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Register("fab", new HotkeySpec("open", "Open fab", "F7"));
        map.Bind(HotkeyMap.ManagerId, "F9");
        map.Bind("fab.open", "F8");
        map.ResetAll();
        Assert.Equal("NumpadDivide", map.KeyFor(HotkeyMap.ManagerId));
        Assert.Equal("F7", map.KeyFor("fab.open"));
    }

    [Fact]
    public void Unknown_id_returns_empty_key()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        Assert.Equal("", map.KeyFor("nobody.nothing"));
    }

    [Fact]
    public void Corrupt_file_gives_defaults()
    {
        using var dir = new TempDir();
        System.IO.File.WriteAllText(dir.File("hotkeys.json"), "[[[");
        var map = new HotkeyMap(dir.Path);
        map.Load();
        Assert.Equal("NumpadDivide", map.KeyFor(HotkeyMap.ManagerId));
    }

    [Fact]
    public void Snapshot_lists_default_keys()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        Assert.Equal("Numpad0", map.Snapshot()[HotkeyMap.ConfigsId]);
    }

    [Fact]
    public void Snapshot_lists_bound_keys()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Bind(HotkeyMap.ConfigsId, "F2");
        Assert.Equal("F2", map.Snapshot()[HotkeyMap.ConfigsId]);
    }

    [Fact]
    public void Replace_binds_given_key()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Replace(new System.Collections.Generic.Dictionary<string, string> { [HotkeyMap.ConsoleId] = "F3" });
        Assert.Equal("F3", map.KeyFor(HotkeyMap.ConsoleId));
    }

    [Fact]
    public void Replace_returns_missing_hotkey_to_default()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Bind(HotkeyMap.ManagerId, "F1");
        map.Replace(new System.Collections.Generic.Dictionary<string, string>());
        Assert.Equal("NumpadDivide", map.KeyFor(HotkeyMap.ManagerId));
    }

    [Fact]
    public void Replace_ignores_unknown_hotkey()
    {
        using var dir = new TempDir();
        var map = new HotkeyMap(dir.Path);
        map.Load();
        map.Replace(new System.Collections.Generic.Dictionary<string, string> { ["ghost.open"] = "F9" });
        Assert.DoesNotContain("ghost.open", map.Snapshot().Keys);
    }}

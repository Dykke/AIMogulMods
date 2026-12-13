using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ProfileStoreTests
{
    private static readonly ModInfo Known = new("known", "Known", "1.0", "zicarius",
        new[] { SettingSpec.Number("cap", "Cap", 0, 100, 1, 50) }, Array.Empty<HotkeySpec>());

    private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> Values(double cap) =>
        new Dictionary<string, IReadOnlyDictionary<string, object>> { ["known"] = new Dictionary<string, object> { ["cap"] = cap } };

    [Fact]
    public void Save_load_round_trip()
    {
        using var dir = new TempDir();
        new ProfileStore(dir.Path).Save("Fast run", Values(70));
        var loaded = new ProfileStore(dir.Path).Load("Fast run");
        Assert.Equal(70.0, loaded!["known"]["cap"]);
        Assert.Equal(new[] { "Fast run" }, new ProfileStore(dir.Path).Names());
    }

    [Fact]
    public void Delete_removes()
    {
        using var dir = new TempDir();
        var store = new ProfileStore(dir.Path);
        store.Save("One", Values(1));
        Assert.True(store.Delete("One"));
        Assert.Null(store.Load("One"));
        Assert.Empty(store.Names());
    }

    [Fact]
    public void Save_rejects_bad_name()
    {
        using var dir = new TempDir();
        Assert.Throws<ArgumentException>(() => new ProfileStore(dir.Path).Save("a/b", Values(1)));
    }

    [Fact]
    public void Export_then_import_round_trip()
    {
        using var dir = new TempDir();
        var store = new ProfileStore(dir.Path);
        store.Save("Share me", Values(33));
        var result = ProfileStore.Import(store.Export("Share me"), new[] { Known });
        Assert.True(result.IsOk);
        Assert.Equal("Share me", result.SuggestedName);
        Assert.Equal(33.0, result.Values["known"]["cap"]);
        Assert.Equal(0, result.SkippedEntries);
    }

    [Fact]
    public void Import_rejects_over_100000_chars()
    {
        var result = ProfileStore.Import("AIMM1:" + new string('A', 100000), new[] { Known });
        Assert.False(result.IsOk);
    }

    [Fact]
    public void Import_rejects_wrong_prefix()
    {
        Assert.False(ProfileStore.Import("hello", new[] { Known }).IsOk);
    }

    [Fact]
    public void Import_rejects_bad_base64()
    {
        Assert.False(ProfileStore.Import("AIMM1:***", new[] { Known }).IsOk);
    }

    [Fact]
    public void Import_counts_unknown_mods_and_keys_as_skipped()
    {
        var json = "{\"format\":1,\"name\":\"Mixed\",\"values\":{\"known\":{\"cap\":70,\"ghost\":1},\"other\":{\"x\":1}}}";
        var result = ProfileStore.Import("AIMM1:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(json)), new[] { Known });
        Assert.True(result.IsOk);
        Assert.Equal(2, result.SkippedEntries);
        Assert.Equal(70.0, result.Values["known"]["cap"]);
        Assert.False(result.Values.ContainsKey("other"));
    }

    [Fact]
    public void Import_cleans_bad_name_chars()
    {
        var json = "{\"format\":1,\"name\":\"a/b<c>\",\"values\":{}}";
        var result = ProfileStore.Import("AIMM1:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(json)), new[] { Known });
        Assert.True(result.IsOk);
        Assert.Equal("abc", result.SuggestedName);
    }

    [Fact]
    public void FreeName_keeps_unused_name()
    {
        using var dir = new TempDir();
        Assert.Equal("Fast run", new ProfileStore(dir.Path).FreeName("Fast run"));
    }

    [Fact]
    public void FreeName_numbers_taken_name()
    {
        using var dir = new TempDir();
        var store = new ProfileStore(dir.Path);
        store.Save("Fast run", Values(1));
        Assert.Equal("Fast run 2", store.FreeName("Fast run"));
    }

    [Fact]
    public void FreeName_skips_taken_numbers()
    {
        using var dir = new TempDir();
        var store = new ProfileStore(dir.Path);
        store.Save("Fast run", Values(1));
        store.Save("Fast run 2", Values(1));
        Assert.Equal("Fast run 3", store.FreeName("Fast run"));
    }

    [Fact]
    public void FreeName_ignores_case_when_matching()
    {
        using var dir = new TempDir();
        var store = new ProfileStore(dir.Path);
        store.Save("fast run", Values(1));
        Assert.Equal("Fast run 2", store.FreeName("Fast run"));
    }

    [Fact]
    public void FreeName_stays_within_max_length()
    {
        using var dir = new TempDir();
        var store = new ProfileStore(dir.Path);
        var full = new string('a', ProfileStore.MaxNameLength);
        store.Save(full, Values(1));
        Assert.True(ProfileStore.IsValidName(store.FreeName(full)));
    }

    private static readonly ModInfo WithHotkey = new("known", "Known", "1.0", "zicarius",
        new[] { SettingSpec.Number("cap", "Cap", 0, 100, 1, 50) }, new[] { new HotkeySpec("open", "Open", "F7") });

    private static string Encoded(string json) => "AIMM1:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

    [Fact]
    public void Import_keeps_installed_hotkey()
    {
        var result = ProfileStore.Import(Encoded("{\"format\":1,\"name\":\"k\",\"values\":{\"_hotkeys\":{\"known.open\":\"F8\"}}}"), new[] { WithHotkey });
        Assert.Equal("F8", result.Values[ProfileStore.HotkeysSection]["known.open"]);
    }

    [Fact]
    public void Import_keeps_manager_hotkey()
    {
        var result = ProfileStore.Import(Encoded("{\"format\":1,\"name\":\"k\",\"values\":{\"_hotkeys\":{\"manager.console\":\"F3\"}}}"), new[] { WithHotkey });
        Assert.Equal("F3", result.Values[ProfileStore.HotkeysSection][HotkeyMap.ConsoleId]);
    }

    [Fact]
    public void Import_skips_hotkey_of_mod_not_installed()
    {
        var result = ProfileStore.Import(Encoded("{\"format\":1,\"name\":\"k\",\"values\":{\"_hotkeys\":{\"ghost.open\":\"F8\"}}}"), new[] { WithHotkey });
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_hotkey_that_is_not_text()
    {
        var result = ProfileStore.Import(Encoded("{\"format\":1,\"name\":\"k\",\"values\":{\"_hotkeys\":{\"known.open\":5}}}"), new[] { WithHotkey });
        Assert.Equal(1, result.SkippedEntries);
    }}

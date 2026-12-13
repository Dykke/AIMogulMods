using System;
using System.Linq;
using System.Text;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ProfileImportLimitsTests
{
    private static readonly ModInfo Mixed = new("mixed", "Mixed", "1.0", "zicarius",
        new[]
        {
            SettingSpec.Number("cap", "Cap", 0, 100, 1, 50),
            SettingSpec.Toggle("flag", "Flag", true),
            SettingSpec.Choice("level", "Level", new[] { "Low", "High" }, "Low"),
            SettingSpec.Button("go", "Go"),
        },
        new[] { new HotkeySpec("open", "Open", "F7") });

    private static ProfileImport Import(string json) =>
        ProfileStore.Import("AIMM1:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(json)), new[] { Mixed });

    private static string Entries(int count) =>
        string.Join(",", Enumerable.Range(0, count).Select(i => $"\"k{i}\":1"));

    private static string Wrap(string values) => "{\"format\":1,\"name\":\"t\",\"values\":" + values + "}";

    [Fact]
    public void Import_accepts_exactly_the_entry_limit()
    {
        var result = Import(Wrap("{\"mixed\":{" + Entries(ProfileStore.MaxImportEntries - 1) + "}}"));
        Assert.True(result.IsOk);
    }

    [Fact]
    public void Import_rejects_more_entries_than_the_limit()
    {
        var result = Import(Wrap("{\"mixed\":{" + Entries(ProfileStore.MaxImportEntries) + "}}"));
        Assert.False(result.IsOk);
    }

    [Fact]
    public void Import_counts_entries_across_mods()
    {
        var half = ProfileStore.MaxImportEntries / 2 + 1;
        var result = Import(Wrap("{\"mixed\":{" + Entries(half) + "},\"other\":{" + Entries(half) + "}}"));
        Assert.False(result.IsOk);
    }

    [Fact]
    public void Import_says_why_it_rejected_too_many_entries()
    {
        var result = Import(Wrap("{\"mixed\":{" + Entries(ProfileStore.MaxImportEntries) + "}}"));
        Assert.Contains("too many", result.Error);
    }

    [Fact]
    public void Import_skips_text_for_a_number_setting()
    {
        var result = Import(Wrap("{\"mixed\":{\"cap\":\"lots\"}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_keeps_no_value_for_a_number_setting_given_text()
    {
        var result = Import(Wrap("{\"mixed\":{\"cap\":\"lots\"}}"));
        Assert.False(result.Values.ContainsKey("mixed"));
    }

    [Fact]
    public void Import_skips_a_number_for_a_toggle()
    {
        var result = Import(Wrap("{\"mixed\":{\"flag\":1}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_number_for_a_choice()
    {
        var result = Import(Wrap("{\"mixed\":{\"level\":2}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_value_for_a_button()
    {
        var result = Import(Wrap("{\"mixed\":{\"go\":true}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_list_value()
    {
        var result = Import(Wrap("{\"mixed\":{\"cap\":[1,2]}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_null_value()
    {
        var result = Import(Wrap("{\"mixed\":{\"cap\":null}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_nested_object_value()
    {
        var result = Import(Wrap("{\"mixed\":{\"cap\":{\"a\":1}}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_text_value_over_the_length_limit()
    {
        var tooLong = new string('a', ProfileStore.MaxValueLength + 1);
        var result = Import(Wrap("{\"mixed\":{\"level\":\"" + tooLong + "\"}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_hotkey_over_the_length_limit()
    {
        var tooLong = new string('F', ProfileStore.MaxValueLength + 1);
        var result = Import(Wrap("{\"_hotkeys\":{\"mixed.open\":\"" + tooLong + "\"}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_skips_a_number_too_big_for_a_double()
    {
        var result = Import(Wrap("{\"mixed\":{\"cap\":1e999}}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_counts_a_mod_entry_that_is_not_an_object_as_skipped()
    {
        var result = Import(Wrap("{\"mixed\":5}"));
        Assert.Equal(1, result.SkippedEntries);
    }

    [Fact]
    public void Import_keeps_a_toggle_given_a_switch_value()
    {
        var result = Import(Wrap("{\"mixed\":{\"flag\":false}}"));
        Assert.Equal(false, result.Values["mixed"]["flag"]);
    }

    [Fact]
    public void Import_keeps_a_choice_given_text()
    {
        var result = Import(Wrap("{\"mixed\":{\"level\":\"High\"}}"));
        Assert.Equal("High", result.Values["mixed"]["level"]);
    }

    [Fact]
    public void Import_with_values_that_is_not_an_object_has_no_values()
    {
        var result = Import(Wrap("[1,2,3]"));
        Assert.Empty(result.Values);
    }

    [Fact]
    public void Import_names_a_profile_with_a_number_for_a_name_Imported()
    {
        var result = Import("{\"format\":1,\"name\":5,\"values\":{}}");
        Assert.Equal("Imported", result.SuggestedName);
    }

    [Fact]
    public void Import_rejects_a_format_given_as_text()
    {
        var result = Import("{\"format\":\"1\",\"name\":\"t\",\"values\":{}}");
        Assert.False(result.IsOk);
    }

    [Fact]
    public void Import_rejects_a_format_number_too_big_for_a_whole_number()
    {
        var result = Import("{\"format\":1e999,\"name\":\"t\",\"values\":{}}");
        Assert.False(result.IsOk);
    }

    [Fact]
    public void Import_rejects_text_nested_deeper_than_the_parser_allows()
    {
        var result = Import(Wrap(new string('[', 200) + new string(']', 200)));
        Assert.False(result.IsOk);
    }

    [Fact]
    public void Import_rejects_a_root_that_is_not_an_object()
    {
        var result = Import("[1]");
        Assert.False(result.IsOk);
    }

    [Fact]
    public void Import_rejects_a_text_that_decodes_to_invalid_utf8_json()
    {
        var result = ProfileStore.Import("AIMM1:" + Convert.ToBase64String(new byte[] { 0xFF, 0xFE, 0x00 }), new[] { Mixed });
        Assert.False(result.IsOk);
    }
}

using System;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModTableRulesTests
{
    [Fact]
    public void A_column_needs_a_width_share_above_zero()
    {
        Assert.Throws<ArgumentException>(() => new ModColumn("Name", 0));
    }

    [Fact]
    public void A_column_width_share_that_is_not_a_number_is_refused()
    {
        Assert.Throws<ArgumentException>(() => new ModColumn("Name", float.NaN));
    }

    [Fact]
    public void A_column_is_text_unless_it_says_it_is_a_number()
    {
        Assert.False(new ModColumn("Name", 1).IsNumber);
    }

    [Fact]
    public void Cells_matches_the_column_count_when_the_row_is_complete()
    {
        Assert.Equal(new[] { "a", "b" }, ModTableRules.Cells(2, new[] { "a", "b" }));
    }

    [Fact]
    public void Cells_pads_a_short_row_with_empty_text()
    {
        Assert.Equal(new[] { "a", "" }, ModTableRules.Cells(2, new[] { "a" }));
    }

    [Fact]
    public void Cells_drops_the_extra_texts_of_a_long_row()
    {
        Assert.Equal(new[] { "a", "b" }, ModTableRules.Cells(2, new[] { "a", "b", "c" }));
    }

    [Fact]
    public void Cells_turns_a_missing_text_into_empty_text()
    {
        Assert.Equal(new[] { "", "b" }, ModTableRules.Cells(2, new string?[] { null, "b" }!));
    }

    [Theory]
    [InlineData(ModNoteKind.Normal, "muted")]
    [InlineData(ModNoteKind.Warning, "warn")]
    [InlineData(ModNoteKind.Error, "")]
    public void A_note_kind_picks_the_games_text_class(ModNoteKind kind, string expected)
    {
        Assert.Equal(expected, ModNoteStyle.ClassOf(kind));
    }

    [Theory]
    [InlineData(ModNoteKind.Normal, null)]
    [InlineData(ModNoteKind.Warning, null)]
    [InlineData(ModNoteKind.Error, "--orange")]
    public void Only_an_error_note_takes_a_theme_colour(ModNoteKind kind, string? expected)
    {
        Assert.Equal(expected, ModNoteStyle.ColorTokenOf(kind));
    }
}

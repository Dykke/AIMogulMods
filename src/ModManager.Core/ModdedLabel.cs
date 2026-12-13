using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal static class ModdedLabel
{
    public const string Text = "[Modded";

    private const char LanguageSeparator = '|';
    private const int NamedMods = 2;

    public static string? Apply(string? name, IReadOnlyList<string>? modNames = null)
    {
        if (string.IsNullOrEmpty(name)) return name;
        var label = LabelFor(modNames ?? Array.Empty<string>());
        return string.Join(LanguageSeparator, name.Split(LanguageSeparator).Select(part => label + " " + Strip(part)));
    }

    private static string LabelFor(IReadOnlyList<string> modNames)
    {
        if (modNames.Count == 0) return Text + "]";
        var shown = modNames.Take(NamedMods).ToList();
        if (modNames.Count > NamedMods) shown.Add($"+{modNames.Count - NamedMods}");
        return $"{Text}: {string.Join(", ", shown)}]";
    }

    private static string Strip(string part)
    {
        if (!part.StartsWith(Text, StringComparison.Ordinal)) return part;
        var end = part.IndexOf("] ", StringComparison.Ordinal);
        return end > 0 ? part.Substring(end + 2) : part;
    }
}

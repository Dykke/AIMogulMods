using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace AIMogulMods.ModManager.Core;

internal sealed class PrivacyFilter
{
    private const int ShortestBareName = 4;

    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

    private const string AfterUsers = @"(?<=\bUsers[\\/]{1,4})";

    private readonly List<(Regex Pattern, string Replacement)> _rules = new();

    public PrivacyFilter(string userProfile, string userName, string computerName)
    {
        var parts = userProfile.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length > 1) Rule(string.Join(@"[\\/]+", parts.Select(Regex.Escape)) + @"(?![\w~])", "%USERPROFILE%");

        var names = new[] { userName, parts.Length > 1 ? parts[parts.Length - 1] : "" }
            .Where(n => n.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        foreach (var name in names) Rule(AfterUsers + Regex.Escape(name) + @"(?![\w~])", "<user>");
        Rule(AfterUsers + @"[^\\/\r\n""':*?<>|]{1,8}~\d(?!\w)", "<user>");

        Rule(@"\b7656119\d{10}\b", "<steam-id>");
        Rule(@"(?<![A-Za-z0-9._%+-])[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}", "<email>");

        foreach (var name in names.Where(n => n.Length >= ShortestBareName)) Rule(Word(name), "<user>");
        if (computerName.Length >= ShortestBareName) Rule(Word(computerName), "<computer>");
    }

    public string Clean(string text) => _rules.Aggregate(text, (current, rule) => rule.Pattern.Replace(current, rule.Replacement));

    private static string Word(string name) => @"(?<!\w)" + Regex.Escape(name) + @"(?!\w)";

    private void Rule(string pattern, string replacement) => _rules.Add((new Regex(pattern, Options), replacement));
}

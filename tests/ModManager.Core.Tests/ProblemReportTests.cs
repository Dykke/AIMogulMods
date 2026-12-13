using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public sealed class ProblemReportTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 12, 14, 0, 0);

    private readonly TempDir _dir = new();
    private readonly PrivacyFilter _filter = new(@"C:\Users\jordan", "jordan", "DESKTOP-9X");

    public void Dispose() => _dir.Dispose();

    private string Make(params ReportEntry[] entries) => ProblemReport.Write(_dir.File("reports"), Now, entries, _filter, 200);

    private static string Read(string zip, string name)
    {
        using var archive = ZipFile.OpenRead(zip);
        using var reader = new StreamReader(archive.GetEntry(name)!.Open());
        return reader.ReadToEnd();
    }

    private string Log(string content)
    {
        var path = _dir.File("game.log");
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void A_text_and_a_log_are_packed_with_names_taken_out()
    {
        var zip = Make(ReportEntry.Of("mods.txt", "by jordan"), ReportEntry.FromFile("logs/game.log", Log(@"C:\Users\jordan\x")));

        Assert.Equal(("by <user>", @"%USERPROFILE%\x"), (Read(zip, "mods.txt"), Read(zip, "logs/game.log")));
    }

    [Fact]
    public void A_missing_log_is_named_and_the_rest_is_still_packed()
    {
        var zip = Make(ReportEntry.FromFile("logs/gone.log", _dir.File("gone.log")));

        Assert.Contains("logs/gone.log: not found", Read(zip, "report.txt"));
    }

    [Fact]
    public void A_log_that_is_still_being_written_is_read()
    {
        var path = _dir.File("open.log");
        using var writer = new StreamWriter(new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read)) { AutoFlush = true };
        writer.Write("so far");

        Assert.Equal("so far", Read(Make(ReportEntry.FromFile("logs/open.log", path)), "logs/open.log"));
    }

    [Fact]
    public void A_long_log_keeps_only_its_end()
    {
        var zip = Make(ReportEntry.FromFile("logs/game.log", Log(new string('a', 500) + "\nthe last line")));

        Assert.Equal("[the start of this log was left out]\nthe last line", Read(zip, "logs/game.log"));
    }

    [Fact]
    public void A_second_report_in_the_same_second_keeps_the_first()
    {
        var first = Make(ReportEntry.Of("mods.txt", "one"));

        var second = Make(ReportEntry.Of("mods.txt", "two"));

        Assert.Equal(("one", "two"), (Read(first, "mods.txt"), Read(second, "mods.txt")));
    }

    [Fact]
    public void The_last_console_log_is_kept_when_a_new_one_starts()
    {
        var path = _dir.File("console.log");
        File.WriteAllText(path, "the crashed session");

        LogRotation.Keep(path);

        Assert.Equal("the crashed session", File.ReadAllText(_dir.File("console-prev.log")));
    }

    [Fact]
    public void Keeping_a_log_that_is_not_there_does_nothing()
    {
        LogRotation.Keep(_dir.File("console.log"));

        Assert.Empty(Directory.GetFiles(_dir.Path));
    }
}

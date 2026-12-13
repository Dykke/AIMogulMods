using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace AIMogulMods.ModManager.Core;

internal static class ProblemReport
{
    public const long MaxBytes = 5 * 1024 * 1024;

    private const string Prefix = "AIMogulMods_report_";
    private const string ContentsName = "report.txt";
    private const string LeftOut = "[the start of this log was left out]\n";

    public static string Write(string folder, DateTime now, IReadOnlyList<ReportEntry> entries, PrivacyFilter filter, long maxBytes = MaxBytes)
    {
        Directory.CreateDirectory(folder);
        var path = FreeName(folder, now);
        var temp = path + ".tmp";
        var contents = new StringBuilder("AI Mogul Mods problem report, made ")
            .Append(now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))
            .Append("\nUser, computer and account names are taken out. Nothing was sent anywhere.\n\n");

        using (var archive = new ZipArchive(new FileStream(temp, FileMode.Create), ZipArchiveMode.Create))
        {
            foreach (var entry in entries)
            {
                var (text, problem) = entry.SourcePath == null ? (entry.Text, null) : ReadEnd(entry.SourcePath, maxBytes);
                if (problem != null)
                {
                    contents.Append(entry.Name).Append(": ").Append(filter.Clean(problem)).Append('\n');
                    continue;
                }
                Add(archive, entry.Name, filter.Clean(text));
                contents.Append(entry.Name).Append('\n');
            }
            Add(archive, ContentsName, contents.ToString());
        }

        File.Move(temp, path);
        return path;
    }

    private static string FreeName(string folder, DateTime now)
    {
        var stem = Path.Combine(folder, Prefix + now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture));
        var path = stem + ".zip";
        for (var n = 2; File.Exists(path); n++) path = $"{stem}_{n}.zip";
        return path;
    }

    private static (string Text, string? Problem) ReadEnd(string path, long maxBytes)
    {
        if (!File.Exists(path)) return ("", "not found");
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var isCut = stream.Length > maxBytes;
            if (isCut) stream.Seek(-maxBytes, SeekOrigin.End);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var text = reader.ReadToEnd();
            if (!isCut) return (text, null);

            var newline = text.IndexOf('\n');
            return (LeftOut + text.Substring(newline + 1), null);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return ("", "could not be read, " + e.Message);
        }
    }

    private static void Add(ZipArchive archive, string name, string text)
    {
        using var writer = new StreamWriter(archive.CreateEntry(name, CompressionLevel.Optimal).Open(), new UTF8Encoding(false));
        writer.Write(text);
    }
}

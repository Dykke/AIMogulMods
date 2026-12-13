using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AIMogulMods.ModManager.Core;

internal sealed class SaveBackups
{
    public const int RollingKept = 3;

    public static readonly TimeSpan RollingEvery = TimeSpan.FromMinutes(20);

    private const string BeforeFolder = "before";
    private const string RollingPrefix = "rolling-";
    private const string RemovalPrefix = "removal-";
    private const string MetaName = "backup.json";
    private const string SummaryExtension = ".summary.json";
    private const string RecoveryExtension = ".recovery";

    private static readonly Regex SaveShape = new(@"^(?<run>[^.]+?)__(auto|manual_\d{8}_\d{6}(_\d+)?)\.json$", RegexOptions.CultureInvariant);
    private static readonly Regex SavedAtField = new("(\"savedAt\"\\s*:\\s*\")[^\"]*(\")", RegexOptions.CultureInvariant);
    private static readonly Regex KindField = new("(\"kind\"\\s*:\\s*\")[^\"]*(\")", RegexOptions.CultureInvariant);

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly string _root;
    private readonly Action<LogLevel, string> _log;
    private readonly Func<DateTime> _now;
    private readonly object _gate = new();

    public SaveBackups(string root, Action<LogLevel, string> log, Func<DateTime> now)
    {
        _root = root;
        _log = log;
        _now = now;
    }

    public static string? RunOf(string savePath)
    {
        var match = SaveShape.Match(Path.GetFileName(savePath));
        return match.Success ? match.Groups["run"].Value : null;
    }

    public static string? NewestSave(string savePath)
    {
        var run = RunOf(savePath);
        var folder = Path.GetDirectoryName(Path.GetFullPath(savePath));
        if (run == null || folder == null || !Directory.Exists(folder)) return null;

        return Directory.GetFiles(folder, run + "__*.json")
            .Where(file => RunOf(file) == run)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();
    }

    public bool BackUpBeforeMods(string savePath)
    {
        lock (_gate)
        {
            var run = RunOf(savePath);
            if (run == null || Directory.Exists(Path.Combine(_root, run, BeforeFolder)) || IsTouchedByMods(savePath, run)) return false;
            return Copy(savePath, run, BeforeFolder);
        }
    }

    public bool BackUpRolling(string savePath)
    {
        lock (_gate)
        {
            var run = RunOf(savePath);
            if (run == null || IsKept(savePath, run)) return false;

            var folder = RollingPrefix + _now().ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
            if (!Copy(savePath, run, folder)) return false;

            foreach (var old in EntriesOf(run).Where(IsRolling).OrderByDescending(e => e.TakenAt).Skip(RollingKept))
                TryDelete(old.Folder);
            return true;
        }
    }

    public bool BackUpBeforeRemoval(string savePath, string modName)
    {
        lock (_gate)
        {
            var run = RunOf(savePath);
            if (run == null) return false;
            var folder = RemovalPrefix + _now().ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
            return Copy(savePath, run, folder, modName);
        }
    }

    public bool BackUpIfDue(string savePath)
    {
        var run = RunOf(savePath);
        if (run == null) return false;

        lock (_gate)
        {
            if (EntriesOf(run).Any(e => IsRolling(e) && _now() - e.TakenAt < RollingEvery)) return false;
        }
        var newest = NewestSave(savePath);
        return newest != null && BackUpRolling(newest);
    }

    public IReadOnlyList<SaveBackup> List()
    {
        lock (_gate)
        {
            if (!Directory.Exists(_root)) return Array.Empty<SaveBackup>();
            return Directory.GetDirectories(_root)
                .SelectMany(run => EntriesOf(Path.GetFileName(run)))
                .OrderByDescending(e => e.TakenAt)
                .ToList();
        }
    }

    public string? Restore(SaveBackup entry)
    {
        lock (_gate)
        {
            try
            {
                var meta = ReadMeta(entry.Folder);
                if (meta == null) return null;

                Directory.CreateDirectory(meta.SourceFolder);
                var target = FreeSlot(meta.SourceFolder, meta.RunId);
                var from = Path.Combine(entry.Folder, meta.SaveName);
                foreach (var file in Directory.GetFiles(entry.Folder).Where(f => Path.GetFileName(f).StartsWith(meta.SaveName + ".", StringComparison.Ordinal)))
                    File.Copy(file, target + Path.GetFileName(file).Substring(meta.SaveName.Length), false);
                if (File.Exists(target + SummaryExtension)) Stamp(target + SummaryExtension);
                File.Copy(from, target, false);
                return target;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                _log(LogLevel.Error, $"Save backup: restoring {entry.SaveName} failed: {e.Message}");
                return null;
            }
        }
    }

    public bool Delete(string runId)
    {
        if (runId.Length == 0 || runId.Contains('.') || runId.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return false;

        lock (_gate)
        {
            var folder = Path.Combine(_root, runId);
            return Directory.Exists(folder) && TryDelete(folder);
        }
    }

    private static bool IsRolling(SaveBackup entry) => !entry.IsBeforeMods && entry.RemovedMod.Length == 0;

    private static bool IsTouchedByMods(string savePath, string run)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(savePath));
        return folder != null && Directory.Exists(folder) && Directory.GetFiles(folder, run + "__*").Any(IsModData);
    }

    private static bool IsModData(string path)
    {
        var extension = Path.GetExtension(path);
        return extension != RecoveryExtension
            && path.EndsWith(".json" + extension, StringComparison.Ordinal)
            && SaveSuffix.IsAllowed(extension);
    }

    private bool IsKept(string savePath, string run)
    {
        var file = new FileInfo(savePath);
        if (!file.Exists) return false;
        return EntriesOf(run)
            .Select(e => ReadMeta(e.Folder))
            .Any(m => m != null && m.SaveName == file.Name && m.SourceLength == file.Length && m.SourceTicks == file.LastWriteTimeUtc.Ticks);
    }

    private bool Copy(string savePath, string run, string folder, string removedMod = "")
    {
        var source = new FileInfo(savePath);
        if (!source.Exists) return false;

        var length = source.Length;
        var ticks = source.LastWriteTimeUtc.Ticks;
        var runFolder = Path.Combine(_root, run);
        var temp = Path.Combine(runFolder, ".new-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(temp);
            var name = source.Name;
            CopyShared(savePath, Path.Combine(temp, name));
            foreach (var data in Directory.GetFiles(source.DirectoryName!, name + ".*"))
            {
                if (IsModData(data) || data.EndsWith(SummaryExtension, StringComparison.Ordinal))
                    CopyShared(data, Path.Combine(temp, Path.GetFileName(data)));
            }

            source.Refresh();
            if (source.Length != length || source.LastWriteTimeUtc.Ticks != ticks)
            {
                _log(LogLevel.Warn, $"Save backup: {name} changed while it was being copied, no copy this time");
                TryDelete(temp);
                return false;
            }

            var (company, gameDate) = DescribedBy(Path.Combine(temp, name + SummaryExtension));
            var meta = new Meta
            {
                RunId = run,
                SaveName = name,
                SourceFolder = source.DirectoryName!,
                SourceLength = length,
                SourceTicks = ticks,
                TakenAt = _now(),
                Company = company,
                GameDate = gameDate,
                RemovedMod = removedMod,
            };
            File.WriteAllText(Path.Combine(temp, MetaName), JsonSerializer.Serialize(meta, Options));
            Directory.Move(temp, Path.Combine(runFolder, folder));
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _log(LogLevel.Error, $"Save backup: copying {source.Name} failed: {e.Message}");
            TryDelete(temp);
            return false;
        }
    }

    private static void CopyShared(string from, string to)
    {
        using var source = new FileStream(from, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var target = new FileStream(to, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        source.CopyTo(target);
    }

    private static (string Company, string GameDate) DescribedBy(string summaryPath)
    {
        if (!File.Exists(summaryPath)) return ("", "");
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(summaryPath));
            var company = TextOf(doc.RootElement, "company");
            return (company.Substring(company.LastIndexOf('|') + 1), TextOf(doc.RootElement, "date"));
        }
        catch (JsonException)
        {
            return ("", "");
        }
    }

    private static string TextOf(JsonElement root, string name) =>
        root.ValueKind == JsonValueKind.Object && root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()!
            : "";

    private void Stamp(string summaryPath)
    {
        var text = File.ReadAllText(summaryPath);
        var savedAt = _now().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        text = SavedAtField.Replace(text, "${1}" + savedAt + "${2}");
        File.WriteAllText(summaryPath, KindField.Replace(text, "${1}manual${2}"));
    }

    private string FreeSlot(string folder, string run)
    {
        var stem = Path.Combine(folder, run + "__manual_" + _now().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture));
        var path = stem + ".json";
        for (var n = 2; File.Exists(path); n++) path = $"{stem}_{n}.json";
        return path;
    }

    private IEnumerable<SaveBackup> EntriesOf(string run)
    {
        var folder = Path.Combine(_root, run);
        if (!Directory.Exists(folder)) yield break;

        foreach (var copy in Directory.GetDirectories(folder))
        {
            var name = Path.GetFileName(copy);
            if (name.StartsWith(".", StringComparison.Ordinal)) continue;
            var meta = ReadMeta(copy);
            if (meta == null || !File.Exists(Path.Combine(copy, meta.SaveName))) continue;

            var bytes = new DirectoryInfo(copy).GetFiles().Sum(f => f.Length);
            yield return new SaveBackup(run, name == BeforeFolder, meta.SaveName, meta.Company, meta.GameDate, meta.TakenAt, bytes, copy, meta.RemovedMod);
        }
    }

    private static Meta? ReadMeta(string folder)
    {
        try
        {
            var path = Path.Combine(folder, MetaName);
            var meta = File.Exists(path) ? JsonSerializer.Deserialize<Meta>(File.ReadAllText(path), Options) : null;
            return meta != null && RunOf(meta.SaveName) == meta.RunId && meta.SourceFolder.Length > 0 ? meta : null;
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private bool TryDelete(string folder)
    {
        try
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _log(LogLevel.Warn, $"Save backup: {folder} could not be removed: {e.Message}");
            return false;
        }
    }

    private sealed class Meta
    {
        public string RunId { get; set; } = "";

        public string SaveName { get; set; } = "";

        public string SourceFolder { get; set; } = "";

        public long SourceLength { get; set; }

        public long SourceTicks { get; set; }

        public DateTime TakenAt { get; set; }

        public string Company { get; set; } = "";

        public string GameDate { get; set; } = "";

        public string RemovedMod { get; set; } = "";
    }
}

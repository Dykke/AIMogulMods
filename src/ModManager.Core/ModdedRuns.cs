using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace AIMogulMods.ModManager.Core;

internal static class ModdedRuns
{
    public const string Extension = ".mods";

    private const string GameSeparator = "__";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    public static string SidecarPath(string savePath) => savePath + Extension;

    public static string GameIdOf(string savePath)
    {
        var name = Path.GetFileName(savePath);
        var cut = name.IndexOf(GameSeparator, StringComparison.Ordinal);
        return cut > 0 ? name.Substring(0, cut) : Path.GetFileNameWithoutExtension(name);
    }

    public static bool IsModded(string savePath) => File.Exists(SidecarPath(savePath));

    public static bool Write(string savePath, IReadOnlyList<string> runningMods, DateTime now)
    {
        if (runningMods.Count == 0 && !RunHasSidecar(savePath)) return false;

        var record = new Record { Version = 1, SavedAt = now.ToString("o"), Mods = runningMods.ToList() };
        File.WriteAllText(SidecarPath(savePath), JsonSerializer.Serialize(record, Options));
        return true;
    }

    public static IReadOnlyList<string> ModsOf(string savePath)
    {
        var path = SidecarPath(savePath);
        if (!File.Exists(path)) return Array.Empty<string>();
        try
        {
            var record = JsonSerializer.Deserialize<Record>(File.ReadAllText(path), Options);
            return record?.Mods ?? new List<string>();
        }
        catch (JsonException)
        {
            return Array.Empty<string>();
        }
    }

    public static IReadOnlyList<string> ModIdsOf(string savePath) => ModsOf(savePath).Select(IdOf).ToList();

    public static IReadOnlyList<string>? LabelIds(string savePath, IReadOnlyList<string> runSavePaths)
    {
        if (IsModded(savePath)) return ModIdsOf(savePath);
        var newest = runSavePaths
            .Where(IsModded)
            .OrderByDescending(p => File.GetLastWriteTimeUtc(SidecarPath(p)))
            .FirstOrDefault();
        return newest == null ? null : ModIdsOf(newest);
    }

    public static IReadOnlyList<string> MissingMods(string savePath, IReadOnlyCollection<string> runningIds) =>
        ModIdsOf(savePath).Where(id => !runningIds.Contains(id)).ToList();

    public static int Remove(string savePath)
    {
        var path = SidecarPath(savePath);
        if (!File.Exists(path)) return 0;
        File.Delete(path);
        return 1;
    }

    private static string IdOf(string label)
    {
        var cut = label.IndexOf(' ');
        return cut > 0 ? label.Substring(0, cut) : label;
    }

    private static bool RunHasSidecar(string savePath)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(savePath));
        return folder != null && SidecarsOf(folder, GameIdOf(savePath)).Any();
    }

    private static IEnumerable<string> SidecarsOf(string folder, string gameId)
    {
        if (!Directory.Exists(folder)) return Array.Empty<string>();
        return Directory.GetFiles(folder, gameId + GameSeparator + "*" + Extension)
            .Where(f => f.EndsWith(Extension, StringComparison.Ordinal));
    }

    private sealed class Record
    {
        public int Version { get; set; }

        public string SavedAt { get; set; } = "";

        public List<string> Mods { get; set; } = new();
    }
}

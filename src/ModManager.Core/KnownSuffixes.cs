using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal sealed class KnownSuffixes
{
    public const int CurrentVersion = 1;

    public const long MaxBytes = 64 * 1024;

    public const int MaxCount = 200;

    private readonly ModSaveFile<KnownSuffixData> _file;
    private readonly string _path;
    private readonly Action<LogLevel, string> _log;
    private readonly HashSet<string> _suffixes = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _gate = new();

    public KnownSuffixes(string folder, Action<LogLevel, string> log)
    {
        _log = log;
        _path = Path.Combine(folder, "save-suffixes");
        _file = new ModSaveFile<KnownSuffixData>("known", CurrentVersion, Check, suffix: ".known", maxBytes: MaxBytes);

        var read = _file.Read(_path);
        if (read.Problem != null) _log(LogLevel.Warn, $"Mod kit: the list of save suffixes: {read.Problem}");
        foreach (var suffix in read.Data?.Suffixes ?? new List<string>())
        {
            if (SaveSuffix.IsAllowed(suffix)) _suffixes.Add(suffix);
        }
    }

    public IReadOnlyCollection<string> Suffixes
    {
        get { lock (_gate) return _suffixes.ToList(); }
    }

    public bool Add(string suffix)
    {
        if (!SaveSuffix.IsAllowed(suffix)) throw new ArgumentException($"The suffix '{suffix}' is not allowed", nameof(suffix));

        lock (_gate)
        {
            if (_suffixes.Contains(suffix)) return false;
            if (_suffixes.Count >= MaxCount) throw new InvalidOperationException($"The manager already knows {MaxCount} save suffixes");

            var all = _suffixes.Append(suffix).OrderBy(s => s, StringComparer.Ordinal).ToList();
            if (!_file.Write(_path, new KnownSuffixData { Suffixes = all }))
                _log(LogLevel.Warn, $"Mod kit: the list of save suffixes could not be opened earlier, so {suffix} is kept for this session only");
            _suffixes.Add(suffix);
            return true;
        }
    }

    public int RemoveFor(string savePath) => Suffixes.Sum(suffix => SaveSuffix.RemoveFiles(savePath, suffix));

    private static string? Check(KnownSuffixData data) =>
        data.Suffixes == null ? "the list is missing" : data.Suffixes.Count > MaxCount ? $"it has more than {MaxCount} entries" : null;
}

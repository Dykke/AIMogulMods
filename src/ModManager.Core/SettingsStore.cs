using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace AIMogulMods.ModManager.Core;

internal sealed class SettingsStore
{
    private const string FileName = "settings.json";

    private readonly string _path;
    private Dictionary<string, Dictionary<string, object>> _values = new();
    private HashSet<string> _disabled = new();

    public SettingsStore(string dataDir)
    {
        Directory.CreateDirectory(dataDir);
        _path = Path.Combine(dataDir, FileName);
    }

    public bool DisableAll { get; set; }

    public bool BlockAchievements { get; set; }

    public bool BackUpSaves { get; set; } = true;

    public string? LoadProblem { get; private set; }

    public void Load()
    {
        _values = new();
        _disabled = new();
        DisableAll = false;
        BlockAchievements = false;
        BackUpSaves = true;
        LoadProblem = null;
        if (!File.Exists(_path)) return;

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(_path));
            var root = doc.RootElement;
            if (root.TryGetProperty("values", out var values) && values.ValueKind == JsonValueKind.Object)
            {
                foreach (var mod in values.EnumerateObject())
                {
                    if (mod.Value.ValueKind != JsonValueKind.Object) continue;
                    var map = new Dictionary<string, object>();
                    foreach (var entry in mod.Value.EnumerateObject())
                    {
                        var value = FromJson(entry.Value);
                        if (value != null) map[entry.Name] = value;
                    }
                    _values[mod.Name] = map;
                }
            }
            if (root.TryGetProperty("disabled", out var disabled) && disabled.ValueKind == JsonValueKind.Array)
            {
                _disabled = disabled.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!).ToHashSet();
            }
            DisableAll = root.TryGetProperty("disableAll", out var all) && all.ValueKind == JsonValueKind.True;
            BlockAchievements = root.TryGetProperty("blockAchievements", out var block) && block.ValueKind == JsonValueKind.True;
            BackUpSaves = !root.TryGetProperty("backUpSaves", out var backUp) || backUp.ValueKind != JsonValueKind.False;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException)
        {
            var bad = $"{_path}.bad-{DateTime.Now:yyyyMMddHHmmss}";
            File.Move(_path, bad, true);
            _values = new();
            _disabled = new();
            LoadProblem = $"settings.json could not be read ({e.Message}); kept as {Path.GetFileName(bad)} and started with defaults";
        }
    }

    public void Save()
    {
        var data = new Dictionary<string, object>
        {
            ["values"] = _values,
            ["disabled"] = _disabled.OrderBy(id => id).ToArray(),
            ["disableAll"] = DisableAll,
            ["blockAchievements"] = BlockAchievements,
            ["backUpSaves"] = BackUpSaves,
        };
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, _path, true);
    }

    public object? Get(string modId, SettingSpec spec)
    {
        var raw = _values.TryGetValue(modId, out var map) && map.TryGetValue(spec.Key, out var value) ? value : null;
        return spec.Normalize(raw);
    }

    public void Set(string modId, string key, object value)
    {
        if (!_values.TryGetValue(modId, out var map)) _values[modId] = map = new Dictionary<string, object>();
        map[key] = value;
    }

    public void ResetMod(string modId) => _values.Remove(modId);

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> Snapshot()
    {
        return _values.ToDictionary(m => m.Key, m => (IReadOnlyDictionary<string, object>)new Dictionary<string, object>(m.Value));
    }

    public void Replace(IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> values)
    {
        _values = values.ToDictionary(m => m.Key, m => m.Value.ToDictionary(e => e.Key, e => e.Value));
    }

    public bool IsModEnabled(string modId) => !_disabled.Contains(modId);

    public void SetModEnabled(string modId, bool isEnabled)
    {
        if (isEnabled) _disabled.Remove(modId);
        else _disabled.Add(modId);
    }

    internal static object? FromJson(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Number => element.TryGetDouble(out var number) && double.IsFinite(number) ? number : null,
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.String => element.GetString(),
            _ => null,
        };
    }
}

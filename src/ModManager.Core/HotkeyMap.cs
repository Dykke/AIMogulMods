using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace AIMogulMods.ModManager.Core;

internal sealed class HotkeyMap
{
    public const string ManagerId = "manager.window";
    public const string ConfigsId = "manager.configs";
    public const string ConsoleId = "manager.console";

    private readonly string _path;
    private readonly List<string> _order = new();
    private readonly Dictionary<string, string> _defaults = new();
    private readonly Dictionary<string, string> _labels = new();
    private Dictionary<string, string> _bound = new();

    public HotkeyMap(string dataDir)
    {
        Directory.CreateDirectory(dataDir);
        _path = Path.Combine(dataDir, "hotkeys.json");
        Add(ManagerId, "Open Mod Manager", "NumpadDivide");
        Add(ConfigsId, "Open Mod configs", "Numpad0");
        Add(ConsoleId, "Open console", "NumpadMultiply");
    }

    public IReadOnlyList<string> Ids => _order;

    public string LabelFor(string hotkeyId) => _labels.TryGetValue(hotkeyId, out var label) ? label : hotkeyId;

    public void Register(string ownerId, HotkeySpec spec) => Add($"{ownerId}.{spec.Id}", spec.Label, spec.DefaultKey);

    public string KeyFor(string hotkeyId)
    {
        if (_bound.TryGetValue(hotkeyId, out var key)) return key;
        return _defaults.TryGetValue(hotkeyId, out var fallback) ? fallback : "";
    }

    public void Bind(string hotkeyId, string key) => _bound[hotkeyId] = key;

    public void ResetAll() => _bound.Clear();

    public IReadOnlyDictionary<string, string> Snapshot() => _order.ToDictionary(id => id, KeyFor);

    public void Replace(IReadOnlyDictionary<string, string> keys)
    {
        _bound = new();
        foreach (var id in _order)
        {
            if (keys.TryGetValue(id, out var key)) _bound[id] = key;
        }
    }

    public IReadOnlyList<string> Conflicts(string hotkeyId)
    {
        var key = KeyFor(hotkeyId);
        if (key.Length == 0) return Array.Empty<string>();
        return IdsFor(key).Where(id => id != hotkeyId).ToArray();
    }

    public IReadOnlyList<string> IdsFor(string key)
    {
        if (key.Length == 0) return Array.Empty<string>();
        return _order.Where(id => KeyFor(id) == key).ToArray();
    }

    public void Load()
    {
        _bound = new();
        if (!File.Exists(_path)) return;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(_path));
            foreach (var entry in doc.RootElement.EnumerateObject())
            {
                if (entry.Value.ValueKind == JsonValueKind.String) _bound[entry.Name] = entry.Value.GetString()!;
            }
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException)
        {
            File.Move(_path, $"{_path}.bad-{DateTime.Now:yyyyMMddHHmmss}", true);
            _bound = new();
        }
    }

    public void Save()
    {
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(_bound, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, _path, true);
    }

    private void Add(string id, string label, string defaultKey)
    {
        if (!_defaults.ContainsKey(id)) _order.Add(id);
        _defaults[id] = defaultKey;
        _labels[id] = label;
    }
}

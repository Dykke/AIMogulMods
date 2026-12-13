using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AIMogulMods.ModManager.Core;

internal sealed class ProfileStore
{
    public const string ExportPrefix = "AIMM1:";
    public const int MaxImportChars = 100000;
    public const int MaxNameLength = 40;
    public const int MaxImportEntries = 1000;
    public const int MaxValueLength = 200;
    public const string HotkeysSection = "_hotkeys";

    private const string TooManyEntries = "Profile has too many entries";

    private static readonly Regex NamePattern = new("^[A-Za-z0-9 _-]{1,40}$");
    private static readonly Regex NameStrip = new("[^A-Za-z0-9 _-]");
    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> NoValues =
        new Dictionary<string, IReadOnlyDictionary<string, object>>();

    private readonly string _path;
    private Dictionary<string, Dictionary<string, Dictionary<string, object>>> _profiles = new();

    public ProfileStore(string dataDir)
    {
        Directory.CreateDirectory(dataDir);
        _path = Path.Combine(dataDir, "profiles.json");
        Read();
    }

    public static bool IsValidName(string name) => NamePattern.IsMatch(name) && name.Trim().Length > 0;

    public IReadOnlyList<string> Names() => _profiles.Keys.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();

    public string FreeName(string name)
    {
        if (!IsTaken(name)) return name;
        for (var number = 2; ; number++)
        {
            var suffix = $" {number}";
            var stem = name.Length + suffix.Length > MaxNameLength ? name.Substring(0, MaxNameLength - suffix.Length).TrimEnd() : name;
            var candidate = stem + suffix;
            if (!IsTaken(candidate)) return candidate;
        }
    }

    public void Save(string name, IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> values)
    {
        if (!IsValidName(name)) throw new ArgumentException($"Profile name '{name}' must be 1 to {MaxNameLength} letters, digits, spaces, - or _");
        _profiles[name] = values.ToDictionary(m => m.Key, m => m.Value.ToDictionary(e => e.Key, e => e.Value));
        Write();
    }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>>? Load(string name)
    {
        if (!_profiles.TryGetValue(name, out var values)) return null;
        return values.ToDictionary(m => m.Key, m => (IReadOnlyDictionary<string, object>)new Dictionary<string, object>(m.Value));
    }

    public bool Delete(string name)
    {
        var removed = _profiles.Remove(name);
        if (removed) Write();
        return removed;
    }

    public string Export(string name)
    {
        if (!_profiles.TryGetValue(name, out var values)) throw new ArgumentException($"No profile named '{name}'");
        var json = JsonSerializer.Serialize(new Dictionary<string, object> { ["format"] = 1, ["name"] = name, ["values"] = values });
        return ExportPrefix + Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }

    public static ProfileImport Import(string text, IReadOnlyCollection<ModInfo> installed)
    {
        text = text.Trim();
        if (text.Length > MaxImportChars) return Fail($"Profile text is longer than {MaxImportChars} characters");
        if (!text.StartsWith(ExportPrefix, StringComparison.Ordinal)) return Fail("Not a Mod Manager profile (it should start with AIMM1:)");

        string json;
        try { json = Encoding.UTF8.GetString(Convert.FromBase64String(text.Substring(ExportPrefix.Length))); }
        catch (FormatException) { return Fail("Profile text is damaged"); }

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (!root.TryGetProperty("format", out var format) || format.ValueKind != JsonValueKind.Number || format.GetInt32() != 1)
                return Fail("Profile was made by a different Mod Manager version");

            var rawName = root.TryGetProperty("name", out var nameElement) && nameElement.ValueKind == JsonValueKind.String ? nameElement.GetString()! : "";
            var name = NameStrip.Replace(rawName, "").Trim();
            if (name.Length > MaxNameLength) name = name.Substring(0, MaxNameLength).Trim();
            if (name.Length == 0) name = "Imported";

            var kinds = installed.ToDictionary(m => m.Id, m => m.Settings.GroupBy(s => s.Key).ToDictionary(g => g.Key, g => g.First().Kind));
            var hotkeyIds = installed.SelectMany(m => m.Hotkeys.Select(h => $"{m.Id}.{h.Id}"))
                .Concat(new[] { HotkeyMap.ManagerId, HotkeyMap.ConfigsId, HotkeyMap.ConsoleId })
                .ToHashSet();
            var values = new Dictionary<string, IReadOnlyDictionary<string, object>>();
            var skipped = 0;
            var entries = 0;
            if (root.TryGetProperty("values", out var all) && all.ValueKind == JsonValueKind.Object)
            {
                foreach (var mod in all.EnumerateObject())
                {
                    if (++entries > MaxImportEntries) return Fail(TooManyEntries);
                    if (mod.Value.ValueKind != JsonValueKind.Object)
                    {
                        skipped++;
                        continue;
                    }
                    var map = new Dictionary<string, object>();
                    foreach (var entry in mod.Value.EnumerateObject())
                    {
                        if (++entries > MaxImportEntries) return Fail(TooManyEntries);
                        var value = SettingsStore.FromJson(entry.Value);
                        if (value != null && IsAccepted(mod.Name, entry.Name, value, kinds, hotkeyIds)) map[entry.Name] = value;
                        else skipped++;
                    }
                    if (map.Count > 0) values[mod.Name] = map;
                }
            }
            return new ProfileImport(true, "", name, values, skipped);
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException)
        {
            return Fail("Profile text is damaged");
        }
    }

    private static ProfileImport Fail(string error) => new(false, error, "", NoValues, 0);

    private static bool IsAccepted(
        string modId,
        string key,
        object value,
        IReadOnlyDictionary<string, Dictionary<string, SettingKind>> kinds,
        IReadOnlySet<string> hotkeyIds)
    {
        if (value is string text && text.Length > MaxValueLength) return false;
        if (modId == HotkeysSection) return value is string && hotkeyIds.Contains(key);
        return kinds.TryGetValue(modId, out var keys) && keys.TryGetValue(key, out var kind) && KindFits(kind, value);
    }

    private static bool KindFits(SettingKind kind, object value) => kind switch
    {
        SettingKind.Number => value is double,
        SettingKind.Toggle => value is bool,
        SettingKind.Choice => value is string,
        _ => false,
    };

    private bool IsTaken(string name) => _profiles.Keys.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));

    private void Read()
    {
        _profiles = new();
        if (!File.Exists(_path)) return;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(_path));
            foreach (var profile in doc.RootElement.EnumerateObject())
            {
                var mods = new Dictionary<string, Dictionary<string, object>>();
                foreach (var mod in profile.Value.EnumerateObject())
                {
                    var map = new Dictionary<string, object>();
                    foreach (var entry in mod.Value.EnumerateObject())
                    {
                        var value = SettingsStore.FromJson(entry.Value);
                        if (value != null) map[entry.Name] = value;
                    }
                    mods[mod.Name] = map;
                }
                _profiles[profile.Name] = mods;
            }
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException)
        {
            File.Move(_path, $"{_path}.bad-{DateTime.Now:yyyyMMddHHmmss}", true);
            _profiles = new();
        }
    }

    private void Write()
    {
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(_profiles, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, _path, true);
    }
}

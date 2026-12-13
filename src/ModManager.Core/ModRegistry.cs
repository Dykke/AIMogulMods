using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal sealed class ModRegistry
{
    private const string Source = "Mod Manager";

    private readonly SettingsStore _settings;
    private readonly HotkeyMap _hotkeys;
    private readonly LogBuffer _log;
    private readonly List<IManagedMod> _mods = new();
    private readonly HashSet<string> _running = new();
    private readonly Dictionary<string, string> _failed = new();

    public ModRegistry(SettingsStore settings, HotkeyMap hotkeys, LogBuffer log)
    {
        _settings = settings;
        _hotkeys = hotkeys;
        _log = log;
    }

    public event Action? Changed;

    public IReadOnlyList<IManagedMod> Mods => _mods;

    public bool IsSafeMode { get; private set; }

    public bool NeedsRestart { get; private set; }

    public bool IsAnyEnabled => _running.Count > 0;

    public IReadOnlyList<string> RunningIds() => _mods.Where(m => _running.Contains(m.Info.Id)).Select(m => m.Info.Id).ToList();

    public IReadOnlyList<string> RunningLabels() =>
        _mods.Where(m => _running.Contains(m.Info.Id)).Select(m => $"{m.Info.Id} {m.Info.Version}").ToList();

    public bool IsRunning(string modId) => _running.Contains(modId);

    public bool IsFailed(string modId) => _failed.ContainsKey(modId);

    public string FailureFor(string modId) => _failed.TryGetValue(modId, out var why) ? why : "";

    public void Register(IManagedMod mod)
    {
        if (ReservedModIds.IsRefused(mod.Info.Id, mod.AssemblyName))
        {
            _log.Add(LogLevel.Warn, Source, $"{mod.Info.Id}: this id is reserved, registration from assembly {mod.AssemblyName} refused");
            return;
        }
        if (_mods.Any(m => m.Info.Id == mod.Info.Id))
        {
            _log.Add(LogLevel.Warn, Source, $"{mod.Info.Id}: registered twice, second copy ignored");
            return;
        }
        _mods.Add(mod);
        foreach (var hotkey in mod.Info.Hotkeys) _hotkeys.Register(mod.Info.Id, hotkey);
        foreach (var spec in mod.Info.Settings.Where(s => s.Kind != SettingKind.Button))
        {
            var value = _settings.Get(mod.Info.Id, spec);
            if (!Guard(mod, "apply", () => mod.ApplySetting(spec.Key, value!))) break;
        }
        Refresh(mod);
        Changed?.Invoke();
    }

    public void SetEnabled(string modId, bool isEnabled)
    {
        _settings.SetModEnabled(modId, isEnabled);
        _settings.Save();
        var mod = Find(modId);
        if (mod != null) Refresh(mod);
        Changed?.Invoke();
    }

    public void SetDisableAll(bool isOn)
    {
        _settings.DisableAll = isOn;
        _settings.Save();
        foreach (var mod in _mods) Refresh(mod);
        Changed?.Invoke();
    }

    public void EnterSafeMode()
    {
        IsSafeMode = true;
        foreach (var mod in _mods) Refresh(mod);
        Changed?.Invoke();
    }

    public object? Change(string modId, string key, object raw)
    {
        var mod = Find(modId);
        var spec = mod?.Info.Settings.FirstOrDefault(s => s.Key == key);
        if (mod == null || spec == null || spec.Kind == SettingKind.Button) return null;

        var value = spec.Normalize(raw)!;
        _settings.Set(modId, key, value);
        _settings.Save();
        if (spec.RequiresRestart) NeedsRestart = true;
        else if (!IsFailed(modId)) Guard(mod, "apply", () => mod.ApplySetting(key, value));
        Changed?.Invoke();
        return value;
    }

    public void ResetMod(string modId)
    {
        var mod = Find(modId);
        if (mod == null) return;
        _settings.ResetMod(modId);
        _settings.Save();
        foreach (var spec in mod.Info.Settings.Where(s => s.Kind != SettingKind.Button))
        {
            if (spec.RequiresRestart) NeedsRestart = true;
            else if (!IsFailed(modId) && !Guard(mod, "apply", () => mod.ApplySetting(spec.Key, spec.Default!))) break;
        }
        Changed?.Invoke();
    }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> ProfileSnapshot()
    {
        var all = _settings.Snapshot().ToDictionary(m => m.Key, m => m.Value);
        all[ProfileStore.HotkeysSection] = _hotkeys.Snapshot().ToDictionary(h => h.Key, h => (object)h.Value);
        return all;
    }

    public void ApplyProfile(IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> values)
    {
        var keys = values.TryGetValue(ProfileStore.HotkeysSection, out var section)
            ? section.Where(e => e.Value is string).ToDictionary(e => e.Key, e => (string)e.Value)
            : new Dictionary<string, string>();
        _hotkeys.Replace(keys);
        _hotkeys.Save();

        var before = _mods.ToDictionary(
            m => m.Info.Id,
            m => m.Info.Settings.Where(s => s.Kind != SettingKind.Button).ToDictionary(s => s.Key, s => _settings.Get(m.Info.Id, s)));
        _settings.Replace(values.Where(m => m.Key != ProfileStore.HotkeysSection).ToDictionary(m => m.Key, m => m.Value));
        foreach (var mod in _mods)
        {
            var id = mod.Info.Id;
            foreach (var spec in mod.Info.Settings.Where(s => s.Kind != SettingKind.Button))
            {
                var value = _settings.Get(id, spec)!;
                _settings.Set(id, spec.Key, value);
                if (spec.RequiresRestart)
                {
                    if (!Equals(before[id][spec.Key], value)) NeedsRestart = true;
                }
                else if (!IsFailed(id) && !Guard(mod, "apply", () => mod.ApplySetting(spec.Key, value))) break;
            }
        }
        _settings.Save();
        Changed?.Invoke();
    }

    public void Press(string modId, string key)
    {
        var mod = Find(modId);
        if (mod != null && IsRunning(modId)) Guard(mod, "button", () => mod.OnButton(key));
    }

    public void Hotkey(string hotkeyId)
    {
        var dot = hotkeyId.IndexOf('.');
        if (dot <= 0) return;
        var modId = hotkeyId.Substring(0, dot);
        var mod = Find(modId);
        if (mod != null && IsRunning(modId)) Guard(mod, "hotkey", () => mod.OnHotkey(hotkeyId.Substring(dot + 1)));
    }

    private IManagedMod? Find(string modId) => _mods.FirstOrDefault(m => m.Info.Id == modId);

    private void Refresh(IManagedMod mod)
    {
        var id = mod.Info.Id;
        var want = !IsSafeMode && !_settings.DisableAll && _settings.IsModEnabled(id) && !IsFailed(id);
        if (want == IsRunning(id)) return;
        if (want)
        {
            if (Guard(mod, "enable", () => mod.SetEnabled(true))) _running.Add(id);
        }
        else
        {
            _running.Remove(id);
            Guard(mod, "disable", () => mod.SetEnabled(false));
        }
    }

    private bool Guard(IManagedMod mod, string operation, Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception e)
        {
            var id = mod.Info.Id;
            if (IsFailed(id)) return false;
            _failed[id] = $"{operation} failed: {e.Message}";
            _log.Add(LogLevel.Error, Source, $"{id}: {operation} failed: {e.Message}");
            if (_running.Remove(id))
            {
                try { mod.SetEnabled(false); }
                catch (Exception again) { _log.Add(LogLevel.Warn, Source, $"{id}: could not switch off after the failure: {again.Message}"); }
            }
            Changed?.Invoke();
            return false;
        }
    }
}

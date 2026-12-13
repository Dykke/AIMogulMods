# HotkeyMap.cs comments
Source: src/ModManager.Core/HotkeyMap.cs

## L48 `public void Replace(IReadOnlyDictionary<string, string> keys)`
Loading a profile: only hotkeys that exist are bound, and any hotkey the profile does not name falls back to its default, matching how settings load.

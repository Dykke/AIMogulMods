using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

public sealed record ModInfo(
    string Id,
    string Name,
    string Version,
    string Author,
    IReadOnlyList<SettingSpec> Settings,
    IReadOnlyList<HotkeySpec> Hotkeys);

using System;
using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core.Tests;

public sealed class FakeMod : IManagedMod
{
    public FakeMod(string id, params SettingSpec[] settings)
    {
        Info = new ModInfo(id, id, "1.0", "test", settings, new[] { new HotkeySpec("go", "Go", "F7") });
    }

    public ModInfo Info { get; }

    public string AssemblyName { get; set; } = "AIMogulMods.Tests";

    public List<(string Key, object Value)> Applied { get; } = new();

    public List<string> Pressed { get; } = new();

    public List<string> Hotkeys { get; } = new();

    public bool IsEnabled { get; private set; }

    public string ThrowOn { get; set; } = "";

    public void ApplySetting(string key, object value)
    {
        if (ThrowOn == "apply") throw new InvalidOperationException("apply broke");
        Applied.Add((key, value));
    }

    public void SetEnabled(bool isEnabled)
    {
        if (ThrowOn == "enable" && isEnabled) throw new InvalidOperationException("enable broke");
        IsEnabled = isEnabled;
    }

    public void OnButton(string key) => Pressed.Add(key);

    public void OnHotkey(string id) => Hotkeys.Add(id);
}

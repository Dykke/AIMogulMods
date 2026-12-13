using System;
using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core.Tests;

internal sealed class FakeRemovalHost : IRemovalHost
{
    public List<string> Calls { get; } = new();
    public bool IsBackupOk { get; set; } = true;
    public bool IsModOn { get; set; } = true;
    public DateTime Now { get; set; } = new(2026, 12, 13, 12, 0, 0);

    public void Save() => Calls.Add("save");

    public bool BackUp(string savePath, string modId)
    {
        Calls.Add($"backup {savePath} {modId}");
        return IsBackupOk;
    }

    public bool IsOn(string modId) => IsModOn;

    public void Switch(string modId, bool isOn) => Calls.Add($"switch {modId} {(isOn ? "on" : "off")}");

    public void Load(string savePath) => Calls.Add($"load {savePath}");

    public void Report(bool isDone, string modId, string detail) => Calls.Add($"report {(isDone ? "done" : "failed")} {modId} {detail}");
}

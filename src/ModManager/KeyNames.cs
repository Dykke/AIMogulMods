using System;
using UnityEngine;

namespace AIMogulMods.ModManager;

internal static class KeyNames
{
    private const string NumpadPrefix = "Numpad";
    private const string KeypadPrefix = "Keypad";

    public static string FromKeyCode(KeyCode code)
    {
        var name = code.ToString();
        return name.StartsWith(KeypadPrefix, StringComparison.Ordinal) ? NumpadPrefix + name.Substring(KeypadPrefix.Length) : name;
    }
}

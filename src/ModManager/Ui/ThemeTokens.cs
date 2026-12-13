using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal sealed class ThemeTokens
{
    public static readonly string[] Names =
    {
        "--page", "--panel", "--raised", "--frame", "--selected", "--line", "--line-strong", "--line-row", "--text", "--text-light",
        "--sub", "--mute", "--cyan", "--cyan-ink", "--cyan-tint", "--cyan-light", "--orange", "--amber", "--green", "--purple",
    };

    private readonly Dictionary<string, Color> _colors = new();
    private readonly Dictionary<string, string> _foundOn = new();

    public event Action? Changed;

    public bool IsComplete => _colors.Count == Names.Length;

    public IEnumerable<string> Missing => Names.Where(n => !_colors.ContainsKey(n));

    public bool Has(string name) => _colors.ContainsKey(name);

    public Color Get(string name) => _colors.TryGetValue(name, out var color) ? color : Color.clear;

    public void Clear()
    {
        _colors.Clear();
        _foundOn.Clear();
    }

    public bool Refresh(VisualElement root)
    {
        var changed = false;
        foreach (var name in Names)
        {
            var property = new CustomStyleProperty<Color>(name);
            for (var element = root; element != null; element = element.parent)
            {
                if (!element.customStyle.TryGetValue(property, out var color)) continue;
                if (!_colors.TryGetValue(name, out var old) || old != color)
                {
                    _colors[name] = color;
                    _foundOn[name] = Describe(element);
                    changed = true;
                }
                break;
            }
        }
        if (changed) Changed?.Invoke();
        return changed;
    }

    public string Report()
    {
        var found = Names.Where(_colors.ContainsKey).Select(n => $"{n}={Hex(_colors[n])}");
        var places = string.Join(", ", _foundOn.Values.Distinct());
        var missing = Missing.ToArray();
        var tail = missing.Length == 0 ? "no missing tokens" : $"missing: {string.Join(" ", missing)}";
        return $"ThemeTokens {_colors.Count}/{Names.Length} on [{places}]: {string.Join(" ", found)}; {tail}";
    }

    public static string Hex(Color color) => $"#{Byte(color.r):X2}{Byte(color.g):X2}{Byte(color.b):X2}{Byte(color.a):X2}";

    private static int Byte(float channel) => (int)Math.Round(Math.Clamp(channel, 0f, 1f) * 255f);

    private static string Describe(VisualElement element)
    {
        var name = string.IsNullOrEmpty(element.name) ? element.GetType().Name : element.name;
        return element.parent == null ? $"{name} (panel root)" : name;
    }
}

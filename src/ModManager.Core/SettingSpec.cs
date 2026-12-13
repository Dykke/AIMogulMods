using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

public sealed record SettingSpec(
    string Key,
    string Label,
    SettingKind Kind,
    object? Default,
    double Min,
    double Max,
    double Step,
    IReadOnlyList<string> Options,
    bool RequiresRestart,
    string Hint)
{
    private static readonly IReadOnlyList<string> NoOptions = Array.Empty<string>();

    public bool IsWholeNumber => Kind == SettingKind.Number && IsWhole(Step) && IsWhole(Min);

    public static SettingSpec Number(string key, string label, double min, double max, double step, double defaultValue, bool requiresRestart = false, string hint = "")
    {
        if (max < min) throw new ArgumentException($"Setting {key}: max {max} is below min {min}");
        var spec = new SettingSpec(key, label, SettingKind.Number, null, min, max, step, NoOptions, requiresRestart, hint);
        return spec with { Default = spec.NormalizeNumber(defaultValue, min) };
    }

    public static SettingSpec Toggle(string key, string label, bool defaultValue, bool requiresRestart = false, string hint = "")
    {
        return new SettingSpec(key, label, SettingKind.Toggle, defaultValue, 0, 0, 0, NoOptions, requiresRestart, hint);
    }

    public static SettingSpec Choice(string key, string label, IReadOnlyList<string> options, string defaultValue, bool requiresRestart = false, string hint = "")
    {
        if (options.Count == 0) throw new ArgumentException($"Setting {key}: a choice needs at least one option");
        var fallback = options.Contains(defaultValue) ? defaultValue : options[0];
        return new SettingSpec(key, label, SettingKind.Choice, fallback, 0, 0, 0, options.ToArray(), requiresRestart, hint);
    }

    public static SettingSpec Button(string key, string label, string hint = "")
    {
        return new SettingSpec(key, label, SettingKind.Button, null, 0, 0, 0, NoOptions, false, hint);
    }

    public object? Normalize(object? raw)
    {
        switch (Kind)
        {
            case SettingKind.Number:
                return NormalizeNumber(raw, (double)Default!);
            case SettingKind.Toggle:
                return raw is bool flag ? flag : Default;
            case SettingKind.Choice:
                return raw is string text && Options.Contains(text) ? text : Default;
            default:
                return null;
        }
    }

    private double NormalizeNumber(object? raw, double fallback)
    {
        double value;
        switch (raw)
        {
            case double d: value = d; break;
            case float f: value = f; break;
            case int i: value = i; break;
            case long l: value = l; break;
            case decimal m: value = (double)m; break;
            default: return fallback;
        }
        return new NumberRule(Min, Max, Step).Normalize(value, fallback);
    }

    private static bool IsWhole(double value) => Math.Abs(value - Math.Round(value)) < 1e-9;
}

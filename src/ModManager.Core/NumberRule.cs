using System;

namespace AIMogulMods.ModManager.Core;

public sealed class NumberRule
{
    public NumberRule(double min, double max, double step = 0)
    {
        if (double.IsNaN(min) || double.IsNaN(max) || max < min) throw new ArgumentException($"The range {min} to {max} is not valid");
        if (double.IsNaN(step) || step < 0) throw new ArgumentException($"The step {step} is not valid");

        Min = min;
        Max = max;
        Step = step;
    }

    public double Min { get; }

    public double Max { get; }

    public double Step { get; }

    public bool IsWhole => IsWholeValue(Step) && IsWholeValue(Min);

    public double Normalize(double raw, double fallback)
    {
        var value = double.IsNaN(raw) || double.IsInfinity(raw) ? fallback : raw;
        if (double.IsNaN(value) || double.IsInfinity(value)) value = Min;
        if (Step > 0) value = Min + Math.Round((value - Min) / Step) * Step;
        value = Math.Clamp(value, Min, Max);
        return Math.Round(value, 10);
    }

    private static bool IsWholeValue(double value) => Math.Abs(value - Math.Round(value)) < 1e-9;
}

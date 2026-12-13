using System;
using System.Globalization;

namespace AIMogulMods.ModManager.Core;

public static class ModFormat
{
    private const string Missing = "-";

    public static string Money(double value)
    {
        if (!IsFinite(value)) return Missing;
        var text = "$" + Math.Abs(value).ToString("N0", CultureInfo.InvariantCulture);
        return value < 0 && Math.Round(value, MidpointRounding.AwayFromZero) != 0 ? "-" + text : text;
    }

    public static string Count(double value) => IsFinite(value) ? value.ToString("N0", CultureInfo.InvariantCulture) : Missing;

    public static string Days(int days) => days == 1 ? "1 day" : days.ToString("N0", CultureInfo.InvariantCulture) + " days";

    public static string Percent(double fraction) =>
        IsFinite(fraction) ? Math.Round(fraction * 100, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture) + "%" : Missing;

    public static string Number(double value, int decimals = 1) =>
        IsFinite(value) ? value.ToString("N" + Math.Clamp(decimals, 0, 10), CultureInfo.InvariantCulture) : Missing;

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
}

using System.Collections.Generic;
using AIMogulMods.Alerts.Core;

namespace AIMogulMods.Alerts;

internal static class AlertConfig
{
    private static readonly Dictionary<AlertKind, AlertMode> Modes = new();

    public static double CashBelow { get; set; }

    public static double MonthsBelow { get; set; } = AlertSettings.Default.MonthsBelow;

    public static void SetMode(AlertKind kind, AlertMode mode) => Modes[kind] = mode;

    public static AlertSettings Current() => new(new Dictionary<AlertKind, AlertMode>(Modes), CashBelow, MonthsBelow);
}

using System.Collections.Generic;

namespace AIMogulMods.Alerts.Core;

public sealed record AlertSettings(IReadOnlyDictionary<AlertKind, AlertMode> Modes, double CashBelow, double MonthsBelow)
{
    private static readonly IReadOnlyDictionary<AlertKind, AlertMode> DefaultModes = new Dictionary<AlertKind, AlertMode>
    {
        [AlertKind.NoResearch] = AlertMode.Pause,
        [AlertKind.LowCash] = AlertMode.Pause,
        [AlertKind.ResearchFinished] = AlertMode.Pause,
        [AlertKind.TrainingFinished] = AlertMode.Pause,
        [AlertKind.BuyoutOffer] = AlertMode.Pause,
        [AlertKind.AppIncident] = AlertMode.Pause,
    };

    public static AlertSettings Default { get; } = new(DefaultModes, 0, 3);

    public AlertMode ModeOf(AlertKind kind)
    {
        if (Modes.TryGetValue(kind, out var mode)) return mode;
        return DefaultModes.TryGetValue(kind, out var fallback) ? fallback : AlertMode.Notify;
    }
}

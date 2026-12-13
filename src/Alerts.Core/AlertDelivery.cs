using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.Alerts.Core;

public static class AlertDelivery
{
    public const int MaxLines = 8;

    public static AlertBatch? Plan(IReadOnlyList<Alert> alerts, AlertSettings settings)
    {
        if (alerts.Count == 0) return null;
        var shouldPause = alerts.Any(a => settings.ModeOf(a.Kind) == AlertMode.Pause);
        return new AlertBatch(alerts.Select(AlertText.Line).ToList(), shouldPause);
    }

    public static AlertBatch Merge(AlertBatch first, AlertBatch second) =>
        new(first.AllLines.Concat(second.AllLines).ToList(), first.ShouldPause || second.ShouldPause);
}

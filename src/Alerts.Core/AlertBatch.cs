using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.Alerts.Core;

public sealed record AlertBatch(IReadOnlyList<string> AllLines, bool ShouldPause)
{
    public IReadOnlyList<string> Lines => AllLines.Count <= AlertDelivery.MaxLines
        ? AllLines
        : AllLines.Take(AlertDelivery.MaxLines - 1).Append($"and {AllLines.Count - AlertDelivery.MaxLines + 1} more.").ToList();
}

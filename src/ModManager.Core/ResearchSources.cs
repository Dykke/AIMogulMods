using System;
using System.Collections.Generic;
using System.Linq;

namespace AIMogulMods.ModManager.Core;

internal static class ResearchSources
{
    public static IReadOnlyList<(string ModId, ResearchItem Item)> Collect(
        IReadOnlyList<(string ModId, Func<IReadOnlyList<ResearchItem>> Items)> sources,
        Action<LogLevel, string> log)
    {
        var all = new List<(string, ResearchItem)>();
        foreach (var (modId, items) in sources.ToList())
        {
            try
            {
                var list = items()?.ToList();
                if (list == null || list.Contains(null!)) log(LogLevel.Warn, $"{modId}: the research list is empty or has an empty entry");
                if (list != null) all.AddRange(list.Where(item => item != null).Select(item => (modId, item)));
            }
            catch (Exception e)
            {
                log(LogLevel.Error, $"{modId}: the research list failed, so none of its research was added: {e}");
            }
        }
        return all;
    }
}

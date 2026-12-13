using System.Collections.Generic;
using AIMogulMods.Alerts.Core;
using AITycoon.Core;

namespace AIMogulMods.Alerts.FactReaders;

internal static class ResearchReader
{
    public static IReadOnlyList<ResearchFact> Jobs(Company me)
    {
        var facts = new List<ResearchFact>();
        for (var i = 0; i < me.research.Count; i++)
        {
            var job = me.research[i];
            facts.Add(new ResearchFact(job.id, job.paused));
        }
        return facts;
    }

    public static IReadOnlyList<NamedFact> Finished(Simulation sim, Company me)
    {
        var facts = new List<NamedFact>();
        for (var i = 0; i < me.technologies.Count; i++)
        {
            var progress = me.technologies[i];
            if (!sim.HasTech(me, progress.techId)) continue;
            facts.Add(new NamedFact($"{progress.techId}:{progress.level}", sim.Tech(progress.techId)?.nameEn ?? progress.techId));
        }
        return facts;
    }
}

using System.Collections.Generic;
using AIMogulMods.Alerts.Core;
using AITycoon.Core;

namespace AIMogulMods.Alerts.FactReaders;

internal static class RivalReader
{
    public static IReadOnlyList<RivalFact> Rivals(Simulation sim, Company me)
    {
        var facts = new List<RivalFact>();
        var companies = sim.State.companies;
        var index = companies.IndexOf(me);
        for (var c = 0; c < companies.Count; c++)
        {
            if (c == index) continue;
            var rival = companies[c];
            for (var i = 0; i < rival.models.Count; i++)
            {
                var model = rival.models[i];
                if (model.kind != ModelKind.Language || model.status != ModelStatus.Selling) continue;
                var score = sim.PublicScore(model);
                if (score > 0) facts.Add(new RivalFact(model.id, $"{model.name} ({rival.nameEn})", score));
            }
        }
        return facts;
    }

    public static double? OwnBest(Simulation sim, Company me)
    {
        double? best = null;
        for (var i = 0; i < me.models.Count; i++)
        {
            var model = me.models[i];
            if (model.kind != ModelKind.Language || !ModelReader.IsOnSale(model.status)) continue;
            var score = sim.PublicScore(model);
            if (score > 0 && (best == null || score > best)) best = score;
        }
        return best;
    }
}

using System.Collections.Generic;
using AIMogulMods.Alerts.Core;
using AITycoon.Core;

namespace AIMogulMods.Alerts.FactReaders;

internal static class SiteReader
{
    public static IReadOnlyList<SiteFact> Read(Simulation sim, Company me)
    {
        var facts = new List<SiteFact>();
        var tick = sim.State.tick;
        for (var i = 0; i < me.centers.Count; i++)
        {
            var center = me.centers[i];
            facts.Add(new SiteFact(center.id, center.name, center.readyAt > tick));
            facts.Add(new SiteFact($"{center.id}:power", $"{center.name} power", center.powerReadyAt > tick));
            for (var e = 0; e < center.expansions.Count; e++)
            {
                var expansion = center.expansions[e];
                facts.Add(new SiteFact(expansion.id, $"{center.name} expansion", expansion.readyAt > tick));
            }
        }
        for (var i = 0; i < me.plants.Count; i++)
        {
            var plant = me.plants[i];
            facts.Add(new SiteFact(plant.id, plant.name, plant.readyAt > tick));
        }
        return facts;
    }
}

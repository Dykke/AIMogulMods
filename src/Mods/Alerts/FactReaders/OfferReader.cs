using System.Collections.Generic;
using AIMogulMods.Alerts.Core;
using AITycoon.Core;

namespace AIMogulMods.Alerts.FactReaders;

internal static class OfferReader
{
    public static IReadOnlyList<NamedFact> Buyouts(Simulation sim, Company me)
    {
        var facts = new List<NamedFact>();
        var state = sim.State;
        var index = state.companies.IndexOf(me);
        for (var i = 0; i < state.acquisitionOffers.Count; i++)
        {
            var offer = state.acquisitionOffers[i];
            if (offer.target != index || offer.resolved || offer.expiresAt <= state.tick) continue;
            facts.Add(new NamedFact(offer.id, state.companies[offer.bidder].nameEn));
        }
        return facts;
    }

    public static IReadOnlyList<NamedFact> Relays(Simulation sim, Company me)
    {
        var facts = new List<NamedFact>();
        var state = sim.State;
        var index = state.companies.IndexOf(me);
        for (var i = 0; i < state.relays.Count; i++)
        {
            var relay = state.relays[i];
            for (var j = 0; j < relay.deals.Count; j++)
            {
                var deal = relay.deals[j];
                if (deal.company != index || deal.offerAt < 0 || deal.offerUntil <= state.tick) continue;
                facts.Add(new NamedFact($"{relay.id}:{deal.offerAt}", relay.nameEn));
            }
        }
        return facts;
    }
}

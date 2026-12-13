using System.Collections.Generic;
using AIMogulMods.Alerts.Core;
using AITycoon.Core;

namespace AIMogulMods.Alerts.FactReaders;

internal static class ServingReader
{
    public static IReadOnlyList<NamedFact> ShortPools(Company me)
    {
        var facts = new List<NamedFact>();
        for (var i = 0; i < me.servingPools.Count; i++)
        {
            var pool = me.servingPools[i];
            for (var m = 0; m < pool.models.Count; m++)
            {
                var served = pool.models[m];
                if ((!served.api || IsServed(me, served.modelId, true)) && (!served.plan || IsServed(me, served.modelId, false))) continue;
                facts.Add(new NamedFact(pool.id, pool.name));
                break;
            }
        }
        return facts;
    }

    public static IReadOnlyList<NamedFact> UnservedContracts(Simulation sim, Company me)
    {
        var facts = new List<NamedFact>();
        var seen = new HashSet<string>();
        var state = sim.State;
        var index = state.companies.IndexOf(me);
        for (var i = 0; i < state.contracts.Count; i++)
        {
            var contract = state.contracts[i];
            if (contract.company != index || contract.isPrivate || contract.expiryAt <= state.tick) continue;
            if (IsServed(me, contract.modelId, true) || !seen.Add(contract.modelId)) continue;
            var name = NameOf(me, contract.modelId);
            if (name != null) facts.Add(new NamedFact(contract.modelId, name));
        }
        return facts;
    }

    public static IReadOnlyList<NamedFact> PlansWithoutModel(Company me)
    {
        var facts = new List<NamedFact>();
        for (var i = 0; i < me.plans.Count; i++)
        {
            var plan = me.plans[i];
            if (!plan.closing && !HasServedModel(me, plan.terms)) facts.Add(new NamedFact(plan.id, plan.terms.name));
        }
        return facts;
    }

    private static bool HasServedModel(Company me, PlanTerms terms)
    {
        for (var m = 0; terms.models != null && m < terms.models.Count; m++)
            if (IsServed(me, terms.models[m].modelId, false)) return true;
        for (var k = 0; terms.allowances != null && k < terms.allowances.Count; k++)
            for (var i = 0; i < me.models.Count; i++)
                if (me.models[i].kind == terms.allowances[k].kind && ModelReader.IsOnSale(me.models[i].status)) return true;
        return false;
    }

    private static bool IsServed(Company me, string modelId, bool isApi)
    {
        for (var i = 0; i < me.deployments.Count; i++)
        {
            var deployment = me.deployments[i];
            if (deployment.modelId == modelId && deployment.api == isApi && deployment.nodes > 0) return true;
        }
        return false;
    }

    private static string? NameOf(Company me, string modelId)
    {
        for (var i = 0; i < me.models.Count; i++)
            if (me.models[i].id == modelId) return me.models[i].name;
        return null;
    }
}

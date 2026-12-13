using System;
using System.Collections.Generic;
using System.Linq;
using AIMogulMods.Alerts.Core;
using AIMogulMods.Alerts.FactReaders;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;

namespace AIMogulMods.Alerts;

internal static class SnapshotReader
{
    private static readonly HashSet<string> Broken = new();

    public static void Reset() => Broken.Clear();

    public static GameSnapshot Read(Simulation sim, long day)
    {
        var state = sim.State;
        var me = sim.Player;
        var notices = NoticeQueue.Shared.Drain();
        return new GameSnapshot(
            state.gameId,
            day,
            me.cash,
            me.lastMonthCost,
            me.lastMonthRevenue,
            Try("research", () => ResearchReader.Jobs(me)),
            Try("finished research", () => ResearchReader.Finished(sim, me)),
            Try("models", () => ModelReader.Read(me)),
            Try("serving pools", () => ServingReader.ShortPools(me)),
            Try("API contracts", () => ServingReader.UnservedContracts(sim, me)),
            Try("consumer plans", () => ServingReader.PlansWithoutModel(me)),
            Try("buyout offers", () => OfferReader.Buyouts(sim, me)),
            Try("relay offers", () => OfferReader.Relays(sim, me)),
            Try("construction", () => SiteReader.Read(sim, me)),
            Try("rival models", () => RivalReader.Rivals(sim, me)),
            Try<double?>("your best model", () => RivalReader.OwnBest(sim, me)),
            Facts(notices, "fab_built"),
            Facts(notices, "design_done"),
            Facts(notices, "app_incident"),
            Facts(notices, "app_news"));
    }

    private static IReadOnlyList<NamedFact> Facts(IEnumerable<ModNotice> notices, string kind) =>
        notices.Where(n => n.Kind == kind).Select(n => new NamedFact(n.Id, n.Text)).ToList();

    private static T? Try<T>(string group, Func<T> read)
    {
        if (Broken.Contains(group)) return default;
        try
        {
            return read();
        }
        catch (Exception e)
        {
            Broken.Add(group);
            AlertRuntime.Log.LogError($"Alerts: reading {group} failed, that alert is off until restart: {e}");
            return default;
        }
    }
}

using System;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;

namespace AIMogulMods.ModManager;

public static class GameClock
{
    private static readonly ClockGate Gate = new();

    private static readonly ModHandlers<Action<Simulation, DateTime>> DailyHandlers = new(IsRunning, ManagerLog.Write);

    private static readonly ModHandlers<Action<Simulation, DateTime>> MonthlyHandlers = new(IsRunning, ManagerLog.Write);

    public static void OnDaily(string modId, Action<Simulation, DateTime> handler) => DailyHandlers.Set(modId, handler);

    public static void OnMonthly(string modId, Action<Simulation, DateTime> handler) => MonthlyHandlers.Set(modId, handler);

    internal static void RaiseDaily(Simulation sim)
    {
        var date = DateOf(sim);
        if (!Gate.TryDaily(date)) return;
        GameActions.Apply(sim);
        DailyHandlers.Each("daily tick", (_, handler) => handler(sim, date));
    }

    internal static void RaiseMonthly(Simulation sim)
    {
        var date = DateOf(sim);
        if (!Gate.TryMonthly(date)) return;
        MonthlyHandlers.Each("monthly tick", (_, handler) => handler(sim, date));
    }

    internal static void Reset() => Gate.Reset();

    private static DateTime DateOf(Simulation sim)
    {
        var date = sim.Date;
        return new DateTime(date.Year, date.Month, date.Day);
    }

    private static bool IsRunning(string modId) => Plugin.Instance.Registry.IsRunning(modId);
}

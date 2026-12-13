using System;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;

namespace AIMogulMods.ModManager;

public static class GameActions
{
    private static readonly ActionQueue<Simulation> Queue = new(id => Plugin.Instance.Registry.IsRunning(id), ManagerLog.Write);

    public static bool Enqueue(string modId, Action<Simulation> action) => Queue.Enqueue(modId, action);

    internal static void Apply(Simulation sim) => Queue.Drain(sim);

    internal static int Clear() => Queue.Clear();
}

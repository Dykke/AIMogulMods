# GameClock.cs comments
Source: src/ModManager/GameClock.cs

## L15 `public static void OnDaily(string modId, Action<Simulation, DateTime> handler) => DailyHandlers.Set(modId, handler);`
Registration by mod id and not a C# `event`: an event would call a switched off mod and one mod's exception would stop the others. The manager calls each mod's handler on its own, inside a try block, and only while the mod is running. The handler runs on the simulation thread, after the game's `Simulation.DailyHardware`, which also runs once when a game starts. It runs at most once per game date: the manager's gate fires only when the date differs from the last date fired (not when it is later), so a repeated tick for the same date is ignored, while a loaded earlier save or a new game still fires. Queued game actions run first, behind the same gate, so a skipped repeat keeps them for the next real day.

## L36 `private static DateTime DateOf(Simulation sim)`
`Simulation.Date` is an `Il2CppSystem.DateTime`, which a mod cannot use with ordinary .NET code. The kit passes a plain `System.DateTime` (year, month, day).

## L34 `internal static void Reset() => Gate.Reset();`
Called when a save loads and when a new game session starts (`GameBootstrap.BeginSession`), so the first tick of the new game fires even when its date equals the last date of the one before.

## L30 `if (!Gate.TryMonthly(date)) return;`
The monthly gate compares (year, month), so a repeat of `Simulation.MonthlyVendors` in the same month is ignored.

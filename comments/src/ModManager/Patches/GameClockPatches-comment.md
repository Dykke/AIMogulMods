# GameClockPatches.cs comments
Source: src/ModManager/Patches/GameClockPatches.cs

## L12 `public static void Apply(Harmony harmony)`
`Simulation.DailyHardware` runs once per game day and `Simulation.MonthlyVendors` once per game month, on the simulation thread (seen in the game in an early test run). They are private game methods, patched by name like the patches of our own mods, which keep working beside these. A new game version that renames one gives a warning line and mods get no calls from it.

## L38 `private static void DailyPostfix(Simulation __instance)`
The drain of queued game actions is not here: it runs inside `GameClock.RaiseDaily` behind the once a day gate, so a repeated tick for the same date neither runs the actions nor the mods' daily handlers twice.

# ClockGate.cs comments
Source: src/ModManager.Core/ClockGate.cs

## L5 `internal sealed class ClockGate`
`Simulation.DailyHardware` can run more than once for the same game date, and a mod's daily line or a queued game action must not run twice for it. The gate fires a date once and then blocks that date until a different one is seen.

## L11 `public bool TryDaily(DateTime date)`
Compares the day with the last day fired and fires when it differs, not when it is later. "Later" would stop a loaded earlier save and a new game from ever firing, because their dates are behind the last date of the game before. The hour is ignored: a repeat of the same day at another hour is still the same day.

## L21 `public bool TryMonthly(DateTime date)`
The same rule on (year, month), kept apart from the day, so the first day of a month fires both and a repeat of either fires neither.

## L32 `public void Reset()`
Called when a save loads and when a new game session starts, so the first tick of that game fires even when its date equals the last date of the one before.

## L13 `lock (_gate)`
The daily tick runs on the simulation thread and a reset comes from the main thread.

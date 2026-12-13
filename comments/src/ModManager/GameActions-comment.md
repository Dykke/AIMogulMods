# GameActions.cs comments
Source: src/ModManager/GameActions.cs

## L11 `public static bool Enqueue(string modId, Action<Simulation> action) => Queue.Enqueue(modId, action);`
The window code holds a display copy of the game (`TycoonUI.S`) and the game simulates on its own thread, so a window never writes game state: it queues here, and the manager runs the action on the simulation thread. The public promise is "applied on the simulation thread, at the latest on the next game day". Today that is the next `Simulation.DailyHardware` (the timing `FabRuntime` proved in game); a faster point can come in a later 1.x release without breaking a mod. A paused game waits, because no day passes. The action must be quick and must read what it needs from the `Simulation` it is given, not from a copy kept in the window.

## L13 `internal static void Apply(Simulation sim) => Queue.Drain(sim);`
Called by `GameClock.RaiseDaily`, after its once a day gate and before the mods' daily handlers, so a handler sees the change an action just made.

## L15 `internal static int Clear() => Queue.Clear();`
Called when another save is loaded and when a new game session starts (`GameBootstrap.BeginSession`), so a change queued in one game never lands in the next. A tick of the old game that is already running when the session starts can still drain the queue first; that needs a window of a mod to queue in the very moment the player starts a new game.
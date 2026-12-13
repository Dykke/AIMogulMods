# SessionPatches.cs comments
Source: src/ModManager/Patches/SessionPatches.cs

## L16 `var original = AccessTools.Method(typeof(GameBootstrap), "BeginSession");`
The game has no single hook for "a new game started". The public `GameBootstrap.NewGame` differs between game versions (1.0.10 added a `bool mini` parameter), but it, and the loads (`fromSave` true), all end in the private `GameBootstrap.BeginSession(Func<Simulation> factory, bool fromSave)`, which builds a new `SimulationHost` for the session. Patching it by name catches a new game whatever its parameters. It is a private method and has not been run in game: a rename gives a warning line and the old limit returns (a queued change can land in the next game).

## L31 `private static void Postfix()`
A postfix, so the session exists before the queue and the gate are reset. It clears the queued game actions (they were meant for the old game) and resets the clock gate so the first day of the new game fires. A load also passes here, then again through `SaveStore.Load`, which is harmless.

## L41 `if (_hasLoggedFailure) return;`
A failure is reported once, not on every game start.

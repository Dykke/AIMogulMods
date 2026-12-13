# ActionQueue.cs comments
Source: src/ModManager.Core/ActionQueue.cs

## L9 `public const int LimitPerMod = 500;`
A mod that queues on every frame with no day passing (the game is paused, a loop that never ends) would grow the queue without bound. 500 is far above what a window queues between two game days; over it, new actions are refused and the mod is told through the return value.

## L24 `public bool Enqueue(string modId, Action<TContext> action)`
Called from the UI thread; the lock only guards the list, the action itself never runs here. The refusal is logged once per mod per drain so a runaway loop does not flood the log.

## L40 `public int Drain(TContext context)`
Runs on the simulation thread. The list is swapped out under the lock and run outside it, so an action may queue another: that one waits for the next drain, a game day later, and cannot make this drain loop forever. Actions of a mod that is switched off are dropped (and logged), not kept: a queued change that appears days after the player switched the mod off would be a surprise. One failing action is logged once per mod and the rest still run.

## L72 `public int Clear()`
Used when another save is loaded, so a change queued for one game never lands in the next.

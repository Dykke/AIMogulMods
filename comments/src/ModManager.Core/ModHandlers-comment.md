# ModHandlers.cs comments
Source: src/ModManager.Core/ModHandlers.cs

## L20 `public void Set(string modId, THandler handler)`
One handler per mod: a mod that registers again (it was switched off and on) replaces its handler and keeps its place in the call order.

## L35 `public void Each(string operation, Action<string, THandler> call) => Run(operation, call, false);`
Calls only mods the manager reports as running. A switched off mod is skipped, not unregistered, so it needs nothing when it comes back.

## L37 `public void EachRegistered(string operation, Action<string, THandler> call) => Run(operation, call, true);`
For work that is the manager's own housekeeping and must not depend on the mod being on, such as removing a mod's file with the save it belonged to.

## L41 `private void Run(string operation, Action<string, THandler> call, bool includeStopped, string? only = null)`
The list is copied first so a handler that registers another (or itself) while the tick runs cannot break the loop.

## L57 `lock (_gate) isFirst = _failed.Add(modId + "|" + operation);`
A failure is logged once per mod and operation, not once per tick: a handler that throws every game day would fill the log. The next call still runs, so a failure that was a one off does not silence the mod.

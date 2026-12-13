# HelloModPlugin.cs comments
Source: examples/HelloMod/HelloModPlugin.cs

## L11 `[BepInDependency(Plugin.Guid)]`
Makes BepInEx load the Mod Manager first, so `ManagedMod.Load` finds the manager to register with. Without it the load order is by file name and the mod may start before the manager.

## L39 `public override ModInfo Info { get; } = new(`
The mod id (`hellomod`) is the key the manager saves settings under and the id a run's modded tag lists. Ids of our own mods (`gpufab`, `alerts`, `airival`, `appstudio`, `modmanager`) are reserved: the manager refuses them from an assembly whose name does not start with `AIMogulMods.`. Pick an id of your own.

## L57 `public IReadOnlyList<HelloDay> RecentDays()`
The simulation thread adds a day to the list and the window thread reads it, so both take the same lock and the window gets a copy. The kit does not lock a mod's own data; a mod shares data between the two threads the way this does, or queues a change (`GameActions`).

## L62 `public override void ApplySetting(string key, object value)`
Plain assignment only. The manager calls this for every saved setting before `OnEnabled`, when the logger and the hooks do not exist yet, and an exception here marks the whole mod as failed.

## L81 `var isQueued = GameActions.Enqueue(ModId, sim => ApplyHello(sim, fee));`
The window and the button run on the UI thread, where the game must not be written, so the change is queued and the manager runs it on the simulation thread on the next game day. It returns false when the mod already has too many actions waiting.

## L86 `protected override void OnEnabled()`
Save data and the game clock are registered here, once per switch on: registering again replaces the earlier handler, so switching the mod off and on never doubles a call. A mod that is switched off gets no daily or monthly call and no save or load call, and the file it wrote stays next to the save, so switching it back on loses nothing.

## L88 `ModSave.Register(this, _save, _ => _data, LoadData);`
The first function gives the manager the data to write whenever the game saves (a manual save and an autosave); returning null means "nothing to keep", and the file is removed. The second runs after every load with the data read, or null when the save has none or the file was damaged, oversized or refused by `HelloData.Check`: start fresh then. The manager logs the reason for a skipped file.

## L102 `private void OnDay(Simulation sim, DateTime date)`
Runs on the simulation thread after the game's own daily hardware step, which also runs once at the start of a game. A handler that must act once a day remembers the date it last acted on. Reading the game here is safe; to change the game from a window, queue the change (`GameActions`).

## L120 `private void ApplyHello(Simulation sim, int fee)`
Runs on the simulation thread on the next game day. The saved counter is changed here, on the same thread that saves it. `ModLedger.Post` moves the cash and writes a line in the Company ledger under its own category; a small fee keeps the example harmless in a real game.

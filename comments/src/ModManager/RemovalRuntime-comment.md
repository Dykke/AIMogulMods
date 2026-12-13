# RemovalRuntime.cs comments
Source: src/ModManager/RemovalRuntime.cs

## L33 `internal static bool CanRemove(string modId) =>`
Only a mod the manager can clean gets the button: kit research, `ModSave` data or a registered cleanup. A mod with none of these, such as Alerts, leaves nothing in a save that stops it loading.

## L56 `internal static void Loaded(string path, Simulation sim)`
Runs in the load postfix, before the loaded game runs, which is the one moment the game state may be changed outside the simulation (the GPU Fab rival cleanup uses the same moment). The postfix is patched to run last, so a mod's own load hook (GPU Fab reads its `.gpufab` file in one) has already run and its cleanup is not undone.

## L68 `internal static void Tick()`
Called each frame from `ManagerHost.Update`. The game saves and loads off the main thread, so switching a mod, loading and showing a notice are queued by the flow and done here on the main thread, in order. The clean game is saved only once it is in and no longer loading.

## L111 `public void Switch(string modId, bool isOn) => Later(() => Plugin.Instance.Registry.SetEnabled(modId, isOn));`
Switching the mod off before the reload means it writes nothing more for this game, so the clean save holds no data of it.

## L139 `ModSave.Forget(modId, sim);`
A switched off mod still receives the loaded game's data (it must not write an old game's data into this one). After a removal it is reset as for a new game, so switching it back on later starts from zero, as the user asked.

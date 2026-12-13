# SaveDataPatches.cs comments
Source: src/ModManager/Patches/SaveDataPatches.cs

## L15 `public static void Apply(Harmony harmony)`
The one set of save patches for every mod. Postfixes, so the game's own save is complete before a mod's data is written, and a failure here can never stop the game saving. `SaveStore.Prepare` is the autosave step (the game builds the save on the simulation thread and writes it later); the mods that wrote sidecars before the kit patched it for the same reason. Harmony allows several postfixes on one method, so the save tag patch and the patches of our mods that have not moved onto the kit run beside these.

## L72 `private static void LoadPostfix(string path, Simulation __result)`
A failed load returns null and nothing is called. A load that works calls every running mod with its data or null.

A load also resets the clock gate (`GameClock.Reset`) before the mods get their data, so the first day of the loaded game fires even when its date equals the last date of the game before. A new game does the same through `SessionPatches`.

## L90 `private static void NewGamePostfix(Simulation __result)`
A new game never passes `SaveStore.Load`, so without this a mod keeps the last game's data and writes it into the new game's file. `Simulation.NewGame` has one caller in game 1.0.11, the new game path, and returns the new game, which `GameBootstrap.BeginSession` does not. Loads never call it.

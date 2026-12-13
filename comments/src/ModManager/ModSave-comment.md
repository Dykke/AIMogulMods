# ModSave.cs comments
Source: src/ModManager/ModSave.cs

## L16 `public static bool Register<T>(IManagedMod mod, ModSaveFile<T> file, Func<Simulation, T?> capture, Action<Simulation, T?> apply) where T : class, IVersioned`
Takes the mod and not only its id because a reserved suffix (`.gpufab` and the like) is allowed only to the matching id from an assembly of ours, like the reserved ids. A refused claim is logged and the mod runs without saving; it is never an exception, so one bad suffix does not switch the mod off.

## L30 `internal static void Save(string operation, string savePath, Simulation sim) => Game.Save(operation, savePath, sim);`
The operation is "save" or "autosave" (`SaveStore.Prepare`) so the log tells which one failed.

## L40 `internal static void Delete(string savePath)`
Reaches every mod that registered in this session, switched on or not, and then every suffix the manager has ever seen a mod claim (the list is kept in the manager's data folder, `save-suffixes.known`), so a deleted save leaves no file of a mod that did not run this session. Only a file that is exactly `<save><known suffix>`, with its temp and set aside copies, is removed.

## L47 `private static void Remember(string modId, string suffix)`
A failure to write the list is a warning only: the mod keeps working and its file is still removed with a deleted save for the rest of the session.

## L38 `internal static void Forget(string modId, Simulation sim) => Game.Reset(modId, sim);`
Used by a safe mod removal: see comments/src/ModManager/RemovalRuntime-comment.md.

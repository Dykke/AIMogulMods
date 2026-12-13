# RemovalPatches.cs comments
Source: src/ModManager/Patches/RemovalPatches.cs

## L29 `harmony.Patch(original, postfix: new HarmonyMethod(typeof(RemovalPatches), postfix) { priority = Priority.Last });`
Last, after every mod's own postfix: on a save the copy is taken only once every mod has written its file beside the save, and on a load the cleanup runs after GPU Fab has attached its `.gpufab` data, so that data is dropped and not attached again.

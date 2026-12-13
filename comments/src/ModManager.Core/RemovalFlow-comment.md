# RemovalFlow.cs comments
Source: src/ModManager.Core/RemovalFlow.cs

## L5 `internal sealed class RemovalFlow`
The order of a safe mod removal and its failure rules, with no game types so every path is unit tested. The plugin's `RemovalRuntime` is the host: it saves, loads and switches mods with the game's own calls. The player side is in `docs/modding/02-manager-api.md`, removing a mod from a game.

## L7 `public static readonly TimeSpan Patience = TimeSpan.FromSeconds(60);`
The game's save is queued and its file arrives later at `SaveStore.Save`. A save that never arrives (a disk error) must not leave the removal waiting forever with the mod switched off. Every step has a patience, counted from when it began: 60 seconds, but 5 minutes while the game loads, as a large save can take more than a minute to load and a slow load must not count as a failure.

## L38 `public void Saved(string path)`
A save that arrives in any other step (an autosave while loading) is not ours and is ignored. The backup comes before anything changes: if it fails the removal stops with the game exactly as it was.

## L48 `if (_host.IsOn(ModId))`
Only a mod this removal switched off is switched back on after a problem. A mod the player had already switched off stays off.

## L63 `public bool ShouldClean(string loadedPath)`
The player loading another game at any step stops the removal: cleaning that game would remove the mod from the wrong company, and saving it would write the wrong game as the clean save. A second load of the first save outside the loading step is ignored, so the game reading that file twice cannot stop a removal that already cleaned.

## L91 `public void Tick()`
Once the mod's data was taken out of the running game (Cleaned, SavingClean), giving up also loads the first save again, so the player is not left in a cleaned game that was never saved, with the mod back on.

## L99 `private void Stop(string problem, bool isReload)`
State is reset before the reload, so the reload's own load postfix sees no removal running and cleans nothing.

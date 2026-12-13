# ManageTab.cs comments
Source: src/ModManager/Ui/ManageTab.cs

## L20 `if (asked != null && IsGameOpen())`
The confirmation for a safe mod removal takes the tab's place instead of opening a second modal: the game tracks one open modal and its paused speed, and a second one froze the game in an earlier test. Leaving the game drops the question.

## L98 `private static void BuildConfirm(TycoonUI ui, VisualElement body, IManagedMod mod)`
The question the player sees before a removal, with the mod's name: what is removed, what stays, that the game is backed up first and saved as a new save, and that the mod is switched off afterwards.

## L113 `private static string RemovedText(string id)`
The manager cannot know what a mod keeps of its own, so it names the two kinds it can see: research, and data kept with the game (`ModSave` or a registered cleanup). The design left the exact wording to the builder.

## L60 `private static void AddPatchList(TycoonUI ui, VisualElement body)`
Game methods that more than one mod patches, by mod name, so a player who sees two mods clash knows where to look. Two mods on one method is often fine, so the rows are not coloured as warnings. The manager's own patches are listed in one line, since every mod that uses the kit goes through them.

## L81 `ui.Text(body, "Mods that change the game without Harmony are not seen here.", "small muted");`
Native hooks (MinHook and the like) do not show in Harmony's list; the plan asks for this line so the list does not claim more than it knows.

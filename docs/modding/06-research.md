# 6. Research

Your mod can add research to the game's own research tree. The player queues it, the lab works on it and your mod asks whether it is done.

## Add research

Register in `Load`, **not** in `OnEnabled`:

```csharp
public override void Load()
{
    ModResearch.Register(Info.Id, Research);
    base.Load();
}

private static IReadOnlyList<ResearchItem> Research() => new[]
{
    new ResearchItem(
        "yourname_mymod_basics",
        "My basics",
        "What this unlocks, in one or two sentences.",
        ResearchPlace.ExistingLine("training"),
        new[] { new ResearchStageSpec("yourname_mymod_basics_1", "Design", WorkDays: 60, Staff: 4) })
    {
        After = "distributed",
    },
};
```

## Ask whether it is done

```csharp
GameClock.OnDaily(Info.Id, (sim, date) =>
{
    if (ModResearch.IsDone(sim, sim.Player, "yourname_mymod_basics")) ApplyMyEffect(sim);
});
```

Mod research has **no bonus of its own**. The effect is whatever your code does when it is done.

## Where it can go

| Place | Call | What the player sees |
|---|---|---|
| One of the game's lines | `ResearchPlace.ExistingLine(lineId)` | Your research among the game's |
| A new line in a game branch | `ResearchPlace.NewLine(branchId, lineId, lineName)` | Your line's name in the research details |
| The shared Mods branch | `ResearchPlace.ModsBranch(lineId, lineName)` | A "Mods" heading |
| A branch of your own | `ResearchPlace.OwnBranch(branchId, branchName, lineId, lineName)` | Your branch's name as a heading |
| Side research under a major | `ResearchPlace.Under(majorId)` | A small dot on that research |

The game's branches and their lines:

| Branch | Lines |
|---|---|
| `foundation` | `base`, `data` |
| `language` | `language`, `reasoning`, `context` |
| `multimodal` | `mmbase`, `image`, `multimodal`, `audio` |
| `efficiency` | `efficiency`, `training` |
| `agents` | `agent`, `safety` |

There is room for two branches of their own across all mods, not two per mod. After that, a line that asked for one goes under Mods. The game shows no branch names, so the headings are drawn by the manager, above the branch's first research, and only when the zoom is close enough to show research names.

`After` is the research that must be done first. Leave it empty and yours hangs from the game's first research, so it can be started on day one. Side research comes after its major only, and nothing can come after side research.

## Find the game's ids

Run this once after a game has loaded, then read the log:

```csharp
var techs = ManagerHost.App!.Data.technologies;
for (var i = 0; i < techs.Count; i++) Log.LogInfo($"{techs[i].id} | {techs[i].line} | {techs[i].nameEn}");
```

## Stages

`new ResearchStageSpec(Id, Name, WorkDays, Staff, Kind, NeedsCompute)`. Stages run one after another. `WorkDays` must be above zero and `Staff` at least 1. `Kind` is one of `design` (the default), `eng`, `data`, `train`, `eval`. A stage with `NeedsCompute: true` needs servers, as the game's training stages do.

## Rivals and auto research

Neither picks your research. Set `RivalsMayResearch = true` to let rivals. The player's auto research never does.

## Rules that protect saves

- **A save with your research done loads only while your mod is installed.** It may be switched off. To stop using your mod, the player presses **Remove from this game** in the Manage tab first, then deletes it ([02-manager-api.md](02-manager-api.md)). Say this where players download your mod.
- **Never change or remove an id after release.** That covers research ids, stage ids, line ids and branch ids. Renaming one breaks saves.
- Ids are shared by every mod and the game, so start each with your mod id.
- Register in `Load`, or a switched off mod loses its research and saves stop loading.

## When something is moved or left out

The manager does not crash on a bad item. Mods are read in the order of their ids. Search `LogOutput.log` for `research`.

A line or branch that clashes, or that the game does not have, **moves** your research and writes why. It is not dropped, because a save with it done would stop loading.

| Problem | What happens |
|---|---|
| `ExistingLine` names a line that is not there | It joins the line of its `After`, or `training` |
| A new line's id belongs to the game or another mod | It joins that line |
| `NewLine` names a branch the game does not have | The line goes under the branch of its `After`, or `efficiency` |
| `OwnBranch` uses a taken branch id | The line goes under Mods |
| `After` names research that is not there (another mod removed or not installed), or two items follow each other | It hangs from the game's first research; side research becomes a major on `training` |

These are **left out**, with a warning: an id the game or another mod has, an empty id, line id or branch id, a stage with no id, no work days or no staff, two stages with one id, and side research under side research.

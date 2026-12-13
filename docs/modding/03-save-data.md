# 3. Data kept with the save

Your data goes into its own file next to the game's save, `<save>.json.<your suffix>`. The game's save is not changed. The manager writes your file on every save and autosave, reads it on every load, tells you when a new game starts and deletes it when the save is deleted.

## Declare the data

```csharp
public sealed class MyData : IVersioned
{
    public const int CurrentVersion = 1;

    public int Version { get; set; } = CurrentVersion;

    public int Count { get; set; }

    public static string? Check(MyData data) => data.Count is < 0 or > 1000000 ? "count is out of range" : null;
}
```

```csharp
private readonly ModSaveFile<MyData> _save = new("yourname_mymod", MyData.CurrentVersion, MyData.Check);
private MyData _data = new();

protected override void OnEnabled() => ModSave.Register(this, _save, sim => _data, (sim, data) => _data = data ?? new MyData());
```

- The first lambda gives the data to write. Return null to write no file (an existing one is removed).
- The second receives the loaded data, or **null when there is none**: a save without your file, or a new game. Start fresh then, or the data of the previous game stays.
- `Check` returns null when the data is sane, or the reason it is not. Check every number: players share saves.

## Versions and limits

When you change the shape of your data, raise `CurrentVersion` and pass `upgrade`, a function from the old data to the new. A file written by a newer version of your mod, a damaged file, one over the size limit (1 MiB unless you pass `maxBytes`) or one your check refuses is renamed to `.bad-<time>`, a warning is logged and your mod starts empty. The size of a file is checked before it is read, so a huge file costs nothing.

Writing data over the limit, or with a version other than `CurrentVersion`, throws: that is a bug in your mod, and the manager logs it once. The old file is kept. A file that could not be opened at all is never overwritten; `Write` returns false for it.

The suffix is `.<mod id>` unless you pass `suffix`. Use a dot, then up to 32 lower case letters, digits, `_` or `-`. A mod has one suffix.

## Two cases to plan for

- **A new game.** `apply` is called with null, as soon as the new game is built.
- **Switched off.** `apply` still runs on every load and new game, so your data always belongs to the open game when you are switched back on. Only keep your data there and change nothing in the game. A switched off mod is not asked to write, so a new save made while it is off has no file of yours.
- **Registered in the middle of a game.** A mod that was off since the game started registers when it is switched on. `apply` is then called at once, before `Register` returns, with the data of the open game. Set up what `apply` uses first.

# 2. Your mod and the manager

## The life of a mod

Your plugin extends `ManagedMod`. BepInEx calls `Load`, and the manager then:

1. registers your mod,
2. calls `ApplySetting` once for every saved setting,
3. calls `OnEnabled`, unless the player switched your mod off or the game started in safe mode.

So `ApplySetting` runs **before** `OnEnabled`. Keep it to plain assignments. Do not log, patch or touch the game there: an exception in it marks your mod as failed and `OnEnabled` never runs.

The player can switch your mod off and on while the game runs. When off, the manager removes the patches you made through the `Patches` property and calls `OnDisabled`. Close your windows there.

An exception in `ApplySetting`, `OnEnabled`, `OnButton` or `OnHotkey` is caught, and the Manage tab and console show what failed. The other mods keep running.

## Settings

Settings are declared once, in `ModInfo`. The manager draws them, saves them, puts them in the player's profiles and gives them back to you. Do not build a settings window of your own.

```csharp
new[]
{
    SettingSpec.Toggle("show_tips", "Show tips", true),
    SettingSpec.Number("fee", "Fee", min: 0, max: 1000, step: 1, defaultValue: 10, hint: "Charged once a day"),
    SettingSpec.Choice("greeting", "Greeting", new[] { "Hello", "Howdy" }, "Hello"),
    SettingSpec.Button("say_hello", "Say hello", "Does it now"),
}
```

```csharp
public override void ApplySetting(string key, object value)
{
    if (key == "show_tips") _showTips = (bool)value;
    if (key == "fee") _fee = (double)value;
    if (key == "greeting") _greeting = (string)value;
}

public override void OnButton(string key)
{
    if (key == "say_hello") SayHello();
}
```

A number arrives as `double`, a toggle as `bool`, a choice as `string`. A button has no value: it calls `OnButton`, only while your mod is on. Add `requiresRestart: true` for a setting that cannot change while the game runs.

## Hotkeys

```csharp
new[] { new HotkeySpec("window", "My Mod: open the window", "F9") }
```

```csharp
public override void OnHotkey(string id)
{
    if (id == "window") _window.Toggle();
}
```

Key names are Unity `KeyCode` names, with `Numpad` in place of `Keypad` (`F9`, `K`, `Numpad7`). The player can rebind them, and the manager marks a key used twice. Mod hotkeys work only while a game is running.

## Notices

```csharp
NoticeQueue.Shared.Post(new ModNotice("my_kind", "yourname_mymod:thing", "Something happened"));
```

A notice is not a pop-up. It goes into a queue that the Alerts mod reads, and Alerts shows only the kinds it knows. Do not rely on a player seeing a notice from a new kind: log it too, or show it in your own window. The queue keeps only the last 50 notices, so with Alerts off or not installed older ones are dropped.

## Removing your mod from a game

The Manage tab has a **Remove from this game** button for a mod the manager can clean. It saves the game, keeps a copy in the Backups tab ("Before removing ..."), switches the mod off, loads the save again with the mod's data taken out, and saves that as a new save. The old save stays in the Load list.

The manager cleans by itself:

- research you add through the kit (`ModResearch`), from the player and every rival: finished, running (its staff and compute are freed), queued, results and model lists;
- data you keep with `ModSave`: none is written to the new save, and your binding is reset as for a new game.

Anything else you keep, register in `Load` (not `OnEnabled`, so a switched off mod can still be removed):

```csharp
ModRemoval.Register(Info.Id, myOwnResearchIds, sim => MyState.Clear());
```

- `myOwnResearchIds`: research you add without the kit. Pass an empty list if there is none.
- The cleanup runs while the game loads, on the game's loading thread, after every mod's own load hook. Change game state and your own fields only, never the UI. Make sure nothing of yours is written beside the new save afterwards.
- If your cleanup throws, nothing new is saved, the old save is loaded again and your mod is switched back on.

Your mod gets the button only if it has kit research, `ModSave` data or a registration. A mod that keeps nothing with the game needs none: deleting it never stops a save from loading.

## Useful members

| Member | What it gives |
|---|---|
| `Plugin.Instance.IsModRunning(id)` | Whether another managed mod is on |
| `Plugin.Instance.DataDir` | The manager's data folder, `%APPDATA%\AIMogulMods` |
| `ManagerHost.View` | The game's UI helper (`TycoonUI`), or null before the UI exists |
| `ManagerHost.App` | The game's `GameBootstrap` |
| `ManagerHost.Root` | The root `VisualElement` of the game's UI |
| `ManagerHost.Frame` | An event raised every frame |
| `ModManagerApi.Version` | The API version. A breaking change raises the first number |

## Ids the manager refuses

`gpufab`, `alerts`, `airival`, `appstudio` and `modmanager` are taken, in any mix of upper and lower case. A mod whose DLL name does not start with `AIMogulMods.` is refused if it uses one of them. Two mods with one id: the second is ignored, with a log line. Prefix your id with your name.

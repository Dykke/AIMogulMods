# Modding AI Mogul with the Mod Manager

This guide is for people who write their own AI Mogul mods in C#. The Mod Manager gives your mod settings, hotkeys, data kept with the save, daily and monthly calls, safe changes to the game, ledger lines, windows that look like the game, and your own research in the game's research tree. You do not have to patch the game for any of that.

Made for Mod Manager API 1.0.0, tested with AI Mogul 1.0.11.

## You need

- AI Mogul on Steam, Windows.
- The patched BepInEx loader and the Mod Manager (see page 1).
- The .NET SDK 9 (mods target .NET 6).
- Some C#. Harmony knowledge helps only if you go beyond what the manager offers.

## Pages

1. [Getting started](01-getting-started.md): install, build the sample, make your own mod
2. [Your mod and the manager](02-manager-api.md): settings, hotkeys, buttons, notices, on and off, removing it from a game
3. [Data kept with the save](03-save-data.md)
4. [Game time, changes and money](04-game-time.md)
5. [Windows and controls](05-windows.md)
6. [Research](06-research.md)
7. [Traps of this game's build](07-traps.md)
8. [Living with other mods](08-other-mods.md)
9. [Releasing your mod](09-releasing.md)
10. [Trust and safety](10-trust.md)

## The sample

`examples/HelloMod` uses every piece in its smallest form. Read it beside these pages. F9 opens its window while a game is running.

## A full mod

`src/Mods/Alerts` is a real mod that players use: it reads the game each day, has a settings row for each alert and pauses the game or shows a message. Its rules live in `src/Alerts.Core` with no game types, so `tests/Alerts.Core.Tests` tests them without the game. It was written before the Mod Kit, so for save data and windows follow the kit pages here rather than Alerts.

# Contributing

Thanks for helping. Pull requests are welcome for the Mod Manager, its Core library, the example mod and the modding guide.

## The rules

- **Licence.** What you contribute comes in under the MIT licence in `LICENSE`.
- **No comments in source files.** Comments live in `comments/`, which mirrors the source path: the comments for `src/ModManager.Core/ModRegistry.cs` are in `comments/src/ModManager.Core/ModRegistry-comment.md`. Each entry names the line and the exact code on it, and says why, not what. Change the companion file in the same pull request as the code.
- **Tests for Core logic.** Rules that need no game types go in `src/ModManager.Core`, with xUnit tests in `tests/ModManager.Core.Tests`. One behaviour per test, no files outside a temp folder.
- **The game's own UI.** Windows are built with the game's `TycoonUI` helpers and theme colours, never a default Unity or IMGUI look. See `docs/modding/05-windows.md`.
- **Game names come from the game.** Do not guess a class, method or field name: check it in your own decompile of your own copy.
- **Builds with 0 warnings.**

## What a pull request must not add

- The game's files, its decompiled code or anything taken from its assets.
- Paths, user names or e-mail addresses from your PC.
- Anything on the review list in `SECURITY.md` without asking first in the pull request.

## Building

`docs/modding/01-getting-started.md` sets up a PC: the loader installed, one game start, then `AIMOGUL_GAME_DIR` set to the game folder. The Core library and its tests build without the game:

```powershell
dotnet test tests\ModManager.Core.Tests
powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-public-source.ps1
```

CI runs both on every pull request. The plugin itself needs the game's interop files, so it is built and tested in the game by the maintainer before a release.

## How a pull request gets in

The maintainer reads every change, runs it in the game when it touches the plugin, and merges it here. It is then carried into the private tree the releases are built from, so a release always holds what was merged.

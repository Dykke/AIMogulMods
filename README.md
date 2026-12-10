# AI Mogul Mods (beta)

Two mods for [AI Mogul](https://store.steampowered.com/app/5584050/) on Windows, by zicarius.

- **Mod Manager**: turn mods on and off, change their settings and keys, and keep your Steam record clean if you want to.
- **GPU Fab**: build a chip fab in a city, design your own chips, use them in your data centers and sell the rest to rivals and the market. The fab pays you at the start of each quarter.

**[Download the latest version](https://github.com/Dykke/AIMogulMods/releases/latest)**

## Before you install

- Tested with AI Mogul **v1.0.11** only, on one PC. A game update can break the mods until a new version is out.
- Single player only.
- **Back up your saves first**: `%USERPROFILE%\AppData\LocalLow\KisekiWorks\AI Mogul\Saves`
- **A save in which you researched a Silicon technology only loads while the mods are installed.** Without them the game shows "error 4-4256" and leaves the save unchanged. Put the mods back and it loads again.
- The fab's balance was tuned in a sandbox game and is not checked over a long normal game. The payout can still be large.

## Install

1. Close AI Mogul.
2. In Steam, right click AI Mogul, then Manage, then Browse local files. This is the folder that holds `AIMogul.exe`.
3. Unzip the pack into that folder. If Windows asks, replace the files.
4. Start the game from Steam. The first start takes about a minute longer and needs the internet, because the loader downloads Unity's base files and builds its own files from your game.
5. If the main menu has a **Mods** entry between Settings and Quit, the install worked.

Your antivirus may warn about `winhttp.dll`. It is the loader's entry point (UnityDoorstop), used by BepInEx mod packs.

## Open the mods

Use the **Mods** entry on the main menu, or in a game the gear menu at the top right. Keys are set for a numpad:

| Key | Opens |
|---|---|
| Numpad / | Mod Manager, mods on and off |
| Numpad 0 | Settings, hotkeys and profiles |
| Numpad * | Console, with a Copy button |
| Numpad 7 | GPU Fab window (while a game is running) |

No numpad? Open Mod configs from the Mods entry and give each key a new one.

The full guide, including how the fab works and how to uninstall, is in `AIMogulMods-README.txt` inside the zip.

## Check your download

In PowerShell, compare the result with the `.sha256` file on the release:

```powershell
Get-FileHash .\AIMogulMods-0.1.0.zip -Algorithm SHA256
```

## Report a problem

[Open an issue](https://github.com/Dykke/AIMogulMods/issues). Say what you did and attach `BepInEx\LogOutput.log` from the game folder. The log can hold folder names from your PC, so read it before you post it.

## Licence and credits

The mods are free to use and are not open source: see [LICENSE.txt](LICENSE.txt). Please link to this page instead of re-uploading the files.

The pack includes [BepInEx](https://github.com/BepInEx/BepInEx) with a small change so it runs on this game, plus [Il2CppInterop](https://github.com/BepInEx/Il2CppInterop) and [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop). See [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt), [LOADER-SOURCE.txt](LOADER-SOURCE.txt) and the [patch](bepinex-be793-aimogul.patch).

Not made by or endorsed by KisekiWorks. No game files, game code or game assets are included.

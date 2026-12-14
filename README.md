# AI Mogul Mods

Mods for [AI Mogul](https://store.steampowered.com/app/5584050/) on Windows, by zicarius.

**[Download the latest release](https://github.com/Dykke/AIMogulMods/releases/latest)**. Install in this order: the loader, the Mod Manager, then the mods, either as one bundle or one zip per mod.

| Zip | What it is | Needs |
|---|---|---|
| `AIMogulLoader-1.0.0.zip` | The loader every BepInEx mod for AI Mogul needs: BepInEx 6.0.0-be.793 (IL2CPP) with one small change so it runs on this game, plus UnityDoorstop. On its own it changes nothing in the game. | nothing |
| `AIMogulModManager-1.0.0.zip` | The Mod Manager: turns mods on and off and holds their settings, keys and profiles. Opens from a Mods entry in the game's menus. Works for any mod built on it, not only ours. | the loader |
| `AIMogulMods-0.4.0.zip` | The bundle: both mods below in one zip. | the loader and the Mod Manager |
| `AIMogulGpuFab-0.5.0.zip` | **GPU Fab** alone: build a chip fab in a city, design your own chips with help from your best AI model, use them in your data centers, build a power equipment factory for your own plants, and sell the rest. | the loader and the Mod Manager |
| `AIMogulAlerts-0.2.0.zip` | **Alerts** alone: pauses the game or shows a message when something needs you (no research, low cash, a finished model, an offer and more). | the loader and the Mod Manager |

The bundle and the single zips hold the same mod files, so take the bundle or the mods you want, not both. Other modders' mods need only the loader, and the Mod Manager if they say so.

## Before you install

- Tested with AI Mogul **v1.0.11** only. A game update can break the loader until a new version is out.
- Single player only.
- Back up your saves first: `%USERPROFILE%\AppData\LocalLow\KisekiWorks\AI Mogul\Saves`

## Install

1. Close AI Mogul.
2. In Steam, right click AI Mogul, then Manage, then Browse local files. This is the folder that holds `AIMogul.exe`.
3. Unzip `AIMogulLoader-1.0.0.zip` into that folder. If Windows asks, replace the files.
4. Start the game from Steam. The first start takes about a minute longer and needs the internet, because the loader downloads Unity's base files and builds its own files from your game. Later starts are normal.
5. Open `BepInEx\LogOutput.log` in the game folder. If it has the line `Chainloader startup complete`, the loader works. Close the game.
6. Unzip `AIMogulModManager-1.0.0.zip` into the same folder, then `AIMogulMods-0.4.0.zip` (or `AIMogulGpuFab-0.5.0.zip` and `AIMogulAlerts-0.2.0.zip`, as you like).
7. Start the game. The main menu has a Mods entry between Settings and Quit: the mods you installed are in its list. Each zip has a read me with the keys and settings.

Your antivirus may warn about `winhttp.dll`. It is the loader's entry point (UnityDoorstop), the same file every BepInEx mod pack uses.

## Already have the 0.1.0 pack?

Unzip the three zips over it as above. If you researched a Silicon technology with GPU Fab, keep GPU Fab installed: that save only loads while it is, or take it out with Remove from this game in the Mod Manager's Manage tab, which writes a copy of the save without it.

## Uninstall

Each zip's read me lists its files. To take everything out, close the game, then delete from the game folder: `winhttp.dll`, `doorstop_config.ini`, the `dotnet` folder, the `BepInEx` folder and the read me files (`AIMogul*-README.txt`). Mod settings are in `%APPDATA%\AIMogulMods`. To switch every mod off without removing anything, rename `winhttp.dll` to `winhttp.dll.off`.

## Check your download

Next to each zip on the release is a `.sha256` file. In PowerShell, in the folder that holds the zip (the loader as the example, the same for the others):

```powershell
Get-FileHash .\AIMogulLoader-1.0.0.zip -Algorithm SHA256
```

The hash must match the one in the `.sha256` file. The only official downloads are the releases on this page.

Releases are signed: next to the `.sha256` is a `.sha256.sig`, made with our release key. To check it, download [allowed_signers](allowed_signers) from this repository into the same folder, then in PowerShell:

```powershell
cmd /c "ssh-keygen -Y verify -f allowed_signers -I zicarius -n file -s AIMogulLoader-1.0.0.zip.sha256.sig < AIMogulLoader-1.0.0.zip.sha256"
```

It must say `Good "file" signature for zicarius`. The key's fingerprint is `SHA256:ZPobQ9jF+j0SSI4BzFjugrb430RopYW2XSntUULLA9A`. Run it through `cmd` as shown: PowerShell cannot feed the file in the way the check needs.

## For modders

You can tell your players to install the loader (and the Mod Manager, if your mod uses it) and then your mod. Please link to this page or to the release instead of re-uploading the zips, so players always get the checked files. How to write a mod for the Mod Manager: [docs/modding](docs/modding/README.md).

## Report a problem

[Open an issue](https://github.com/Dykke/AIMogulMods/issues). Say what you did and attach `BepInEx\LogOutput.log` from the game folder. The log can hold folder names from your PC, so read it before you post it.

## Licence and credits

The loader is [BepInEx](https://github.com/BepInEx/BepInEx) with a small change so it runs on this game, plus [Il2CppInterop](https://github.com/BepInEx/Il2CppInterop) and [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop). BepInEx and UnityDoorstop are under the LGPL 2.1 and Il2CppInterop under the LGPL 3.0. Where to get the source of each part and what was changed: [LOADER-SOURCE.txt](LOADER-SOURCE.txt), the [patch](bepinex-be793-aimogul.patch) and [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt). The same files are inside the zip, in `BepInEx\AIMogulLoader\`.

The Mod Manager, the Alerts mod, the example mod and the modding guide, whose source is in this repository, are under the MIT licence in [LICENSE](LICENSE). Forks: please read [NOTICE](NOTICE). GPU Fab is not open source: its licence is `LICENSE.txt` in the mods zip.

Not made by or endorsed by KisekiWorks. No game files, game code or game assets are included.

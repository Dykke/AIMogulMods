# AI Mogul Mods

Mods for [AI Mogul](https://store.steampowered.com/app/5584050/) on Windows, by zicarius.

Right now this page has one download: **the AI Mogul Loader**, the base that every BepInEx mod for AI Mogul needs. It is BepInEx 6.0.0-be.793 (IL2CPP) with one small change so it runs on this game, plus UnityDoorstop. On its own it changes nothing in the game. It lets mods load, ours and anyone else's.

**[Download the loader](https://github.com/Dykke/AIMogulMods/releases/latest)** (`AIMogulLoader-1.0.0.zip`)

The Mod Manager and GPU Fab are not available at the moment. The 0.1.0 pack was taken down, and both come back later as their own downloads on this page.

## Before you install

- Tested with AI Mogul **v1.0.11** only. A game update can break the loader until a new version is out.
- Single player only.
- Back up your saves first: `%USERPROFILE%\AppData\LocalLow\KisekiWorks\AI Mogul\Saves`

## Install

1. Close AI Mogul.
2. In Steam, right click AI Mogul, then Manage, then Browse local files. This is the folder that holds `AIMogul.exe`.
3. Unzip `AIMogulLoader-1.0.0.zip` into that folder. If Windows asks, replace the files.
4. Start the game from Steam. The first start takes about a minute longer and needs the internet, because the loader downloads Unity's base files and builds its own files from your game. Later starts are normal.
5. Open `BepInEx\LogOutput.log` in the game folder. If it has the line `Chainloader startup complete`, the install worked.

Then add the mods you want, the way their own read me says. Most go in `BepInEx\plugins`.

Your antivirus may warn about `winhttp.dll`. It is the loader's entry point (UnityDoorstop), the same file every BepInEx mod pack uses.

## Already have the 0.1.0 pack?

It keeps working. It holds the same loader, so you do not need this download as well. If you researched a Silicon technology with GPU Fab, keep the mods installed: that save only loads while they are.

## Uninstall

Close the game, then delete from the game folder: `winhttp.dll`, `doorstop_config.ini`, the `dotnet` folder, the `BepInEx` folder and `AIMogulLoader-README.txt`. To switch every mod off without removing anything, rename `winhttp.dll` to `winhttp.dll.off`.

## Check your download

Next to the zip on the release is a `.sha256` file. In PowerShell, in the folder that holds the zip:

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

You can tell your players to install this loader and then your mod. Please link to this page or to the release instead of re-uploading the zip, so players always get the checked file.

## Report a problem

[Open an issue](https://github.com/Dykke/AIMogulMods/issues). Say what you did and attach `BepInEx\LogOutput.log` from the game folder. The log can hold folder names from your PC, so read it before you post it.

## Licence and credits

The loader is [BepInEx](https://github.com/BepInEx/BepInEx) with a small change so it runs on this game, plus [Il2CppInterop](https://github.com/BepInEx/Il2CppInterop) and [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop). BepInEx and UnityDoorstop are under the LGPL 2.1 and Il2CppInterop under the LGPL 3.0. Where to get the source of each part and what was changed: [LOADER-SOURCE.txt](LOADER-SOURCE.txt), the [patch](bepinex-be793-aimogul.patch) and [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt). The same files are inside the zip, in `BepInEx\AIMogulLoader\`.

The Mod Manager, the Alerts mod, the example mod and the modding guide, whose source is in this repository, are under the MIT licence in [LICENSE](LICENSE). Forks: please read [NOTICE](NOTICE).

Not made by or endorsed by KisekiWorks. No game files, game code or game assets are included.

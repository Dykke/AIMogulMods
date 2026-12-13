# 9. Releasing your mod

## Before you pack

- Build in Release with no debug files, so your DLL does not carry paths from your PC (`<DebugType>none</DebugType>`).
- Never ship the game's files: no interop DLLs, no `Assembly-CSharp`, no assets, no decompiled code.
- Do not ship the loader or the manager inside your zip. Say which versions your mod needs.
- Test on a game without your development files.

## Pack

Keep the folder layout of the game, so a player unzips into the game folder:

```
BepInEx\plugins\MyMod\YourName.MyMod.dll
```

Publish a SHA256 beside the zip:

```powershell
Get-FileHash MyMod-1.0.0.zip -Algorithm SHA256
```

You can also sign that hash with the OpenSSH tools that come with Windows (`ssh-keygen -Y sign -f <your key> -n file MyMod-1.0.0.zip.sha256`) and publish your public key, so players can tell your download from a repacked one.

## Tell the player

- The game and manager versions you tested.
- If your mod adds research: a save with it done loads only while the mod is installed.
- Where `LogOutput.log` is, for bug reports. The manager's **Make report** button packs the logs with personal names taken out.
- That mods do not turn Steam achievements off, unless the player turns that switch on in the manager.

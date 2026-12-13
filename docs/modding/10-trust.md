# 10. Trust and safety

Say this plainly to your players, and hold to it yourself.

- **Every BepInEx plugin has full access to the PC.** It can read and write your files and use the network, like any program you run.
- **The Mod Manager does not sandbox mods.** Its crash guard and safe mode protect against broken mods, not hostile ones.
- **The manager cannot vouch for a mod.** It does not check who made a DLL.
- **Switching a mod off is not removing it.** Its code is still loaded, and its research stays. To stop using a mod in a game, press **Remove from this game** in the Manage tab, then close the game and delete its folder.
- **Install mods only from people you trust**, from their own release page. A copy reposted elsewhere may have been changed.

Our own downloads come only from the releases of `github.com/Dykke/AIMogulMods`, each with a `.sha256` file. To check one:

```powershell
Get-FileHash <zip> -Algorithm SHA256
```

Compare it with the text in the `.sha256` file.

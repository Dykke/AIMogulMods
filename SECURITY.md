# Security

## Report a problem

Found a way for a mod, a save or a download to harm a player? Do not open a public issue. Use **Report a vulnerability** on the Security tab of this repository, so it stays private until a fix is out. Say what you did, what happened, and the versions of the game, the loader and the manager.

Plain bugs go in the issues, with `BepInEx\LogOutput.log`.

## Official downloads

The only official downloads are the releases of `github.com/Dykke/AIMogulMods`. A copy posted anywhere else may have been changed, even when it carries our name.

Every zip comes with a `.sha256` file. To check a zip, in PowerShell in its folder:

```powershell
Get-FileHash <zip> -Algorithm SHA256
```

The hash must match the text in the `.sha256` file.

Each `.sha256` also has a `.sha256.sig` beside it, signed with our release key. The public key is in `allowed_signers` in this repository. Download that file into the same folder, then check the signature with the OpenSSH client that comes with Windows. In PowerShell, run it through `cmd` exactly as shown, since PowerShell cannot feed a file to a program the way this check needs:

```powershell
cmd /c "ssh-keygen -Y verify -f allowed_signers -I zicarius -n file -s <zip>.sha256.sig < <zip>.sha256"
```

It must say `Good "file" signature for zicarius`. Then compare the hash as above.

## If the release key is lost or stolen

1. A notice goes at the top of the read me and on the Steam thread, naming the releases that can no longer be trusted.
2. A new key is made and its public key added to `allowed_signers`.
3. The old key stays in `allowed_signers` with `valid-before` set to the day it was lost, so older downloads still check and newer ones signed with it do not.

## What the manager does not do

Every BepInEx plugin has full access to the PC. The Mod Manager does not sandbox mods and cannot vouch for one it did not build. Install mods only from people you trust, from their own release page.

## Review list for pull requests

A pull request that does any of these needs an explicit yes from the maintainer, and an entry in `release/public-source-allow.txt` where the source check asks for one:

- network access of any kind;
- file access outside the game folder and `%APPDATA%\AIMogulMods`;
- new native code or DLLs;
- a new package source, or a package without a fixed version;
- starting a process;
- loading code from bytes or from a file (`Assembly.Load` and its kin);
- a change to the loader patch without its rebuild hash.

The CI build runs on pull requests with read only access and no secrets, and never runs code from a fork with write access.

# Directory.Build.props comments
Source: Directory.Build.props

## L4 `<GameDir Condition="'$(GameDir)' == ''">$(AIMOGUL_GAME_DIR)</GameDir>`
The game folder is never written into a committed file. Order of precedence: `-p:GameDir=` on the command line, then the environment variable `AIMOGUL_GAME_DIR`, then the git-ignored `Directory.Build.local.props` of this PC.

## L7 `<Import Project="$(MSBuildThisFileDirectory)Directory.Build.local.props" ... />`
Imported only while `GameDir` is still empty, so the variable and the command line win over the file. The file holds one line, this PC's `GameDir`, and is never committed (`.gitignore`).

## L9 `<PropertyGroup Condition="'$(GameDir)' != ''">`
The core and interop folders are only defined when a game folder is known. Core libraries and test projects never read them, so they build with no game installed.

## L20 `<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>`
Every project writes a `packages.lock.json` that is committed, so a restore on another PC (or in CI with `--locked-mode`) gets the same package versions and hashes.

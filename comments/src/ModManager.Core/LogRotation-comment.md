# LogRotation.cs comments
Source: src/ModManager.Core/LogRotation.cs

## L11 `public static void Keep(string path)`
Logs start empty each game start, so after a crash the lines that explain it were gone by the time the player could report it. A failure to keep the old one is not worth a message: the manager is not logging yet.

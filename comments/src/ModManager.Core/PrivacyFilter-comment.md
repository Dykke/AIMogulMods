# PrivacyFilter.cs comments
Source: src/ModManager.Core/PrivacyFilter.cs

## L11 `private const int ShortestBareName = 4;`
A shorter name on its own would take letters out of ordinary words and numbers, so it is only removed from paths.

## L29 `Rule(AfterUsers + @"[^\\/\r\n""':*?<>|]{1,8}~\d(?!\w)", "<user>");`
Windows short names (`JORDAN~1`), which temp folder paths often use.

## L32 `Rule(@"(?<![A-Za-z0-9._%+-])...@...", "<email>");`
The look behind makes a match start only at the start of a run. Without it a long unbroken line in a log takes quadratic time and freezes the game.

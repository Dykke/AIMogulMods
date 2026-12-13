# ModFormat.cs comments
Source: src/ModManager.Core/ModFormat.cs

## L10 `public static string Money(double value)`
The same figures GPU Fab and App Studio show (`$1,235`), always with the invariant culture so a player's regional settings do not change the text. A negative amount reads `-$1,235` (the mods before the kit showed `$-1,235`), and an amount that rounds to zero shows no minus sign. A value that is not a number is a dash, never `NaN`.

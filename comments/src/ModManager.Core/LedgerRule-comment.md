# LedgerRule.cs comments
Source: src/ModManager.Core/LedgerRule.cs

## L5 `public static string? Refusal(double amount, string category)`
A NaN or infinite amount added to the player's cash would poison every figure after it, so such a line is refused before it reaches the game.

## L12 `public static double CashToAdd(bool isPosted, double cashBefore, double cashAfter, double amount) =>`
The game's `Simulation.Ledger` moves the cash and writes the line in one call. When the call fails the cash may or may not have moved already, so the fallback adds the amount only when the cash is exactly as it was; that way a half done post is never paid twice. Same rule as `FabLedger` and `StudioLedger`.

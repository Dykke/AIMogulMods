# ModLedger.cs comments
Source: src/ModManager/ModLedger.cs

## L16 `public static void Post(Simulation sim, Company company, double amount, string category, bool isOperating)`
Moves the company's cash and writes the line in the game's Company ledger in one step, through the game's private `Simulation.Ledger(Company, double, string, bool)`, found by reflection once. It is the logic of `FabLedger` and `StudioLedger`, kept in one place. Call it on the simulation thread (inside a queued game action or a daily or monthly handler). The category is free text and shows as written; do not reuse a category the game uses for its own lines, so the player can tell the mod's lines apart. `isOperating` says whether the line counts as operating income or cost in the game's reports.

## L39 `if (_ledger == null) ManagerLog.Write(LogLevel.Warn, "Mod ledger: Simulation.Ledger not found, mod money reaches the player's cash but not the ledger");`
The warning appears once. Without the method the money still arrives, only the line is missing.

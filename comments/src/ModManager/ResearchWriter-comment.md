# ResearchWriter.cs comments
Source: src/ModManager/ResearchWriter.cs

## L13 `private const string Category = "mod";`
A category the game does not have, so mod research lists no bonus total.

## L21 `private static TechnologyGraph.Group[]? _gameBranches;`
The branches as the game built them, kept once so a second data load never appends a branch twice.

## L49 `var lines = plan.Lines.Select(line => NewLine(data, line, _gameBranches)).ToList();`
Everything is built before anything is added, so a failure leaves the game data as it was.

## L63 `private static bool IsWritten(GameData data)`
A second call on the same data must add nothing, a fresh data object must get everything again.

## L32 `public static IReadOnlyList<string> IdsOf(string modId) =>`
The ids of a mod's research as planned this session, for removing that mod from a game. A skipped item never reached the game, so it is not listed.

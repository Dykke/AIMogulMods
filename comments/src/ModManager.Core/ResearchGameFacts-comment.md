# ResearchGameFacts.cs comments
Source: src/ModManager.Core/ResearchGameFacts.cs

## L7 `IReadOnlyCollection<string> SideTechs,`
The ids of the game's minor research (those with a parent), so a mod cannot hang side research under one.

## L10 `string FirstTech);`
The id of the game's one technology with no prerequisite, the root of its tree.

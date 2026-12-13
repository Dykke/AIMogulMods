# ModResearch.cs comments
Source: src/ModManager/ModResearch.cs

## L14 `public static void Register(string modId, Func<IReadOnlyList<ResearchItem>> items)`
Called from a mod's Load, not OnEnabled: a switched off mod keeps its research, or a save with it done would not load.

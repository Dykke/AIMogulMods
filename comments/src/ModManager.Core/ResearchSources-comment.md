# ResearchSources.cs comments
Source: src/ModManager.Core/ResearchSources.cs

## L9 `public static IReadOnlyList<(string ModId, ResearchItem Item)> Collect(`
The sources are copied first, so a list that registers more research while read does not end the loop. A mod's list is its own code. Each is copied inside the try, so one that fails halfway adds nothing and the other mods' research is still added.

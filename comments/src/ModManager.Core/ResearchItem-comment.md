# ResearchItem.cs comments
Source: src/ModManager.Core/ResearchItem.cs

## L5 `public sealed record ResearchItem(string Id, string Name, string Description, ResearchPlace Place, IReadOnlyList<ResearchStageSpec> Stages)`
What a modder writes. Public and part of the Mod Kit API: saves hold the Id and the stage ids, so a mod must never rename them after release. After is the one thing it comes after; it is empty for research that follows nothing.

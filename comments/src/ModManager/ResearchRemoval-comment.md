# ResearchRemoval.cs comments
Source: src/ModManager/ResearchRemoval.cs

## L11 `public static string Run(Simulation sim, ICollection<string> ids)`
The GPU Fab rival cleanup (src/Mods/GpuFab/RivalResearchCleanup.cs), made general and run for every company, the player included. These five lists are every place a save keeps a research id (checked in the decomp's `Company` and `AIModel`). Anything left would make the save fail to load once the research is gone from the game.

## L25 `if (jobs > 0)`
A running job held staff and compute. Assigning staff and sharing compute again frees them, so they are not left busy on research that no longer exists.

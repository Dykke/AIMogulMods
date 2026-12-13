# PatchOwners.cs comments
Source: src/ModManager.Core/PatchOwners.cs

## L9-L13 `public static string NameOf(string ownerId, IReadOnlyDictionary<string, string> names)`
A mod can patch under more than one Harmony id: GPU Fab and App Studio use `<guid>.research` beside their main one. An id counts as its mod when it is the mod's id or starts with it and a dot; the longest match wins, so `a.b` beats `a`. The dot keeps `gpufabulous` from counting as `gpufab`. An id nobody claims is shown as it is.

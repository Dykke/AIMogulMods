# ModSaveClaims.cs comments
Source: src/ModManager.Core/ModSaveClaims.cs

## L8 `private static readonly Dictionary<string, string> Reserved = new(StringComparer.OrdinalIgnoreCase)`
The suffixes our own mods already wrote into players' saves (`.gpufab`, `.rivals`, `.appstudio`) and the manager's `.mods` tag. Each belongs to one id and only to an assembly of ours, like the reserved ids, so another mod cannot read or replace a fab's data. A new mod of ours that keeps its old suffix adds it here.

## L20 `public string? Claim(string modId, string assemblyName, string suffix)`
Returns the reason a claim is refused, or null. One suffix per mod, and one mod per suffix, so two mods never write the same file.

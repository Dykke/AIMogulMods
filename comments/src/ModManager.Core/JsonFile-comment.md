# JsonFile.cs comments
Source: src/ModManager.Core/JsonFile.cs

## L13 `Converters = { new JsonStringEnumConverter() },`
Enums are written as names so a file stays readable and survives a reordered enum. Numbers are still read, so a file written by a mod that used numbers loads.

## L22 `public static void WriteAtomic(string path, string text)`
The text goes to `<path>.tmp` and then replaces the file, so a game that stops in the middle of a save leaves the old file, never half of a new one.

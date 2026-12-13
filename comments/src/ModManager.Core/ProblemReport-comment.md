# ProblemReport.cs comments
Source: src/ModManager.Core/ProblemReport.cs

## L12 `public const long MaxBytes = 5 * 1024 * 1024;`
A mod that logs every frame makes a huge log. The end is what matters, and the zip must stay small enough to attach to an issue.

## L55 `private static (string Text, string? Problem) ReadEnd`
The game and BepInEx hold their logs open, so the file is opened sharing everything.

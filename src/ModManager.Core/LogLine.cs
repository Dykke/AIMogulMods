using System;

namespace AIMogulMods.ModManager.Core;

internal sealed record LogLine(DateTime Time, LogLevel Level, string Source, string Text);

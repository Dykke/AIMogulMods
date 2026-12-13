using System.Collections.Generic;

namespace AIMogulMods.ModManager.Core;

internal sealed record PatchedMethod(string Method, IReadOnlyList<string> Owners);

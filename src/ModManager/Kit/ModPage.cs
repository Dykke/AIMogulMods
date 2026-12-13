using System;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Kit;

public sealed record ModPage(string Title, Action<TycoonUI, VisualElement> Build, Action? Refresh = null);

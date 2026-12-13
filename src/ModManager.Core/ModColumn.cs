using System;

namespace AIMogulMods.ModManager.Core;

public sealed class ModColumn
{
    public ModColumn(string title, float flex, bool isNumber = false)
    {
        if (!(flex > 0) || float.IsInfinity(flex)) throw new ArgumentException($"The width share of column '{title}' must be above zero, not {flex}", nameof(flex));

        Title = title;
        Flex = flex;
        IsNumber = isNumber;
    }

    public string Title { get; }

    public float Flex { get; }

    public bool IsNumber { get; }
}

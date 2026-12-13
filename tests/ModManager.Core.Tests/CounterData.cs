namespace AIMogulMods.ModManager.Core.Tests;

public sealed class CounterData : IVersioned
{
    public int Version { get; set; }

    public int Counter { get; set; }

    public string Label { get; set; } = "";
}

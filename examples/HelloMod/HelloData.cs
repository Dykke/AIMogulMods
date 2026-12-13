using AIMogulMods.ModManager.Core;

namespace AIMogulMods.HelloMod;

public sealed class HelloData : IVersioned
{
    public const int CurrentVersion = 1;

    private const int Limit = 10_000_000;

    public int Version { get; set; } = CurrentVersion;

    public int Hellos { get; set; }

    public int Days { get; set; }

    public static string? Check(HelloData data) =>
        data.Hellos is < 0 or > Limit || data.Days is < 0 or > Limit ? "a counter is out of range" : null;
}

using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Caskets;

public sealed class CasketCasing : IStringRepresentable
{
    private readonly string _name;

    private CasketCasing(string name) => _name = name;

    internal static CasketCasing None { get; } = new("air");
    internal static CasketCasing Obsidian { get; } = new("obsidian");
    internal static CasketCasing Stone { get; } = new("stone");
    internal static CasketCasing Basalt { get; } = new("basalt");

    internal static HashSet<CasketCasing> All { get; } = new() { None, Obsidian, Stone, Basalt };

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}

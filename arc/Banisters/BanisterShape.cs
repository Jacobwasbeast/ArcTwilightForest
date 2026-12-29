using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Banisters;

public sealed class BanisterShape : IStringRepresentable
{
    private readonly string _name;

    private BanisterShape(string name, int index)
    {
        _name = name;
        Index = index;
    }

    internal static BanisterShape Short { get; } = new("short", 0);
    internal static BanisterShape Tall { get; } = new("tall", 1);
    internal static BanisterShape Connected { get; } = new("connected", 2);

    internal static HashSet<BanisterShape> All { get; } = new() { Short, Tall, Connected };

    internal int Index { get; }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}

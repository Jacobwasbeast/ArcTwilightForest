using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Ironwork;

public sealed class FenceSide : IStringRepresentable
{
    private readonly string _name;

    private FenceSide(string name) => _name = name;

    internal static FenceSide None { get; } = new("none");
    internal static FenceSide Middle { get; } = new("middle");
    internal static FenceSide Bottom { get; } = new("bottom");
    internal static FenceSide Top { get; } = new("top");
    internal static FenceSide Full { get; } = new("full");

    internal static HashSet<FenceSide> All { get; } = new() { None, Middle, Bottom, Top, Full };

    internal static FenceSide Of(bool above, bool below)
    {
        if (above)
            return below ? Middle : Bottom;
        return below ? Top : Full;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}

using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Candles;

public sealed class CandleLighting : IStringRepresentable
{
    private readonly string _name;

    private CandleLighting(string name) => _name = name;

    internal static CandleLighting None { get; } = new("none");
    internal static CandleLighting Normal { get; } = new("normal");
    internal static CandleLighting Dim { get; } = new("dim");
    internal static CandleLighting Ominous { get; } = new("ominous");

    internal static HashSet<CandleLighting> All { get; } = new() { None, Normal, Dim, Ominous };

    internal static EnumProperty<CandleLighting> Property { get; } = new("lighting", typeof(CandleLighting), All);

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}

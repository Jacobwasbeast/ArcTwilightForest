using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Braziers;

public sealed class BrazierLight : IStringRepresentable
{
    private readonly string _name;

    private BrazierLight(string name, int glow, float flame, int smokeInterval)
    {
        _name = name;
        Glow = glow;
        Flame = flame;
        SmokeInterval = smokeInterval;
    }

    internal static BrazierLight Off { get; } = new("off", 0, 0.0f, 0);
    internal static BrazierLight Dim { get; } = new("dim", 4, 0.25f, 10);
    internal static BrazierLight Half { get; } = new("half", 6, 0.5f, 4);
    internal static BrazierLight Bright { get; } = new("bright", 9, 0.75f, 2);
    internal static BrazierLight Full { get; } = new("full", 12, 1.0f, 1);

    internal static EnumProperty<BrazierLight> Property { get; } = new("light", typeof(BrazierLight),
        new HashSet<BrazierLight> { Off, Dim, Half, Bright, Full });

    internal int Glow { get; }
    internal float Flame { get; }
    internal int SmokeInterval { get; }
    internal bool IsLit => Glow > 0;

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}

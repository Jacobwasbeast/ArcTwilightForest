using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Candles;

internal sealed class SkullKind
{
    private SkullKind(int type, string mob)
    {
        Type = type;
        Name = mob + "_skull_candle";
        WallName = mob + "_wall_skull_candle";
        Floor = new StandingSkullCandleBlock(this);
        Wall = new WallSkullCandleBlock(this);
        Item = new ArcItemSettings().EquipmentSlot(stack => EquipmentSlot.Head).Apply(new SkullCandleItem(this));
    }

    internal static SkullKind[] All { get; } =
    {
        new(0, "skeleton"),
        new(1, "wither_skeleton"),
        new(2, "zombie"),
        new(3, "player"),
        new(4, "creeper")
    };

    internal int Type { get; }
    internal string Name { get; }
    internal string WallName { get; }
    internal StandingSkullCandleBlock Floor { get; }
    internal WallSkullCandleBlock Wall { get; }
    internal Item Item { get; }

    internal static SkullKind Of(SkullBlock skull) => skull.Type < All.Length ? All[skull.Type] : null;
}

using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Ominous;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Items;

namespace ArcTwilightForest.Candles;

internal static class TwilightCandles
{
    private const float CandleStrength = 0.1f;
    private const float SkullStrength = 1.0f;
    private const float CandelabraStrength = 1.5f;

    internal static CandelabraBlock Candelabra { get; private set; }
    internal static BlockEntityType<OminousCandleEntity> OminousType { get; private set; }
    internal static BlockEntityType<SkullCandleEntity> SkullType { get; private set; }
    internal static BlockEntityType<CandelabraEntity> CandelabraType { get; private set; }

    internal static void Register()
    {
        CandleFlames.Register();
        AddCandles();
        AddSkulls();
        Candelabra = BuildingBlocks.Add("candelabra", new CandelabraBlock(),
            ArcBlockSettings.Of(Material.Decoration).Strength(CandelabraStrength));
        CandelabraType = TwilightRegistry.AddType("candelabra", () => new CandelabraEntity(), Candelabra);
        TwilightOminous.Register();
    }

    private static void AddCandles()
    {
        var ominous = new Block[CandleColour.All.Length];
        foreach (CandleColour colour in CandleColour.All)
        {
            BuildingBlocks.Add(colour.Name, colour.Candle, Wax());
            DispenserBlock.DispenserRegistry.Add(Item.ByBlock(colour.Candle), new CandleDispensing());
            ominous[colour.Index] = TwilightRegistry.AddBlock("ominous_" + colour.Name, colour.Ominous, Wax());
        }

        OminousType = TwilightRegistry.AddType("ominous_candle", () => new OminousCandleEntity(), ominous);
    }

    private static void AddSkulls()
    {
        var skulls = new Block[SkullKind.All.Length * 2];
        for (int i = 0; i < SkullKind.All.Length; ++i)
        {
            SkullKind kind = SkullKind.All[i];
            HeadwearDispensing.Register(kind.Item);
            skulls[i * 2] = BuildingBlocks.Add(kind.Name, kind.Floor, kind.Item, Bone());
            skulls[i * 2 + 1] = TwilightRegistry.AddBlock(kind.WallName, kind.Wall, Bone());
        }

        SkullType = TwilightRegistry.AddType("skull_candle", () => new SkullCandleEntity(), skulls);
        SkullCandles.Register();
    }

    private static ArcBlockSettings Wax() =>
        ArcBlockSettings.Of(Material.Decoration).Strength(CandleStrength).Sounds(SoundType.Cloth);

    private static ArcBlockSettings Bone() => ArcBlockSettings.Of(Material.Decoration).Strength(SkullStrength);
}

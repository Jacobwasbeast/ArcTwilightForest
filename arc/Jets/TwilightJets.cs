using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Jets;

internal static class TwilightJets
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    internal static BlockEntityType<SmokerBlockEntity> SmokerType { get; private set; }
    internal static BlockEntityType<FireJetBlockEntity> JetType { get; private set; }
    internal static Block Smoker { get; private set; }
    internal static Block FireJet { get; private set; }

    internal static void Register()
    {
        JetSparks.Register();
        ArcBlockSettings wild = ArcBlockSettings.Of(Material.Grass, MaterialColor.Grass)
            .Strength(Hardness, Resistance).Sounds(SoundType.Grass);
        ArcBlockSettings encased = ArcBlockSettings.Of(Material.Wood, MaterialColor.Sand)
            .Strength(Hardness, Resistance).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).BreakByHand(false);
        Smoker = BuildingBlocks.Add("smoker", new SmokerBlock(Material.Grass, MaterialColor.Grass),
            wild);
        Block encasedSmoker = BuildingBlocks.Add("encased_smoker", new EncasedSmokerBlock(), encased);
        SmokerType = TwilightRegistry.AddType("smoker", () => new SmokerBlockEntity(), Smoker, encasedSmoker);
        FireJet = BuildingBlocks.Add("fire_jet", new FireJetBlock(Material.Grass, MaterialColor.Grass),
            wild.TicksRandomly());
        Block encasedJet = BuildingBlocks.Add("encased_fire_jet", new EncasedFireJetBlock(), encased);
        JetType = TwilightRegistry.AddType("flame_jet", () => new FireJetBlockEntity(), FireJet, encasedJet);
    }
}

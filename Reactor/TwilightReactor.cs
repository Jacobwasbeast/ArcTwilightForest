using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Reactor;

internal static class TwilightReactor
{
    private const float ReactorHardness = 10.0f;
    private const float ReactorResistance = 6.0f;
    private const float DebrisHardness = 0.3f;
    private const float FakeHardness = 50.0f;
    private const float FilledResistance = 2000.0f;

    internal static Block Reactor { get; private set; }
    internal static Block Debris { get; private set; }
    internal static Block FakeGold { get; private set; }
    internal static Block FakeDiamond { get; private set; }
    internal static BlockEntityType<ReactorBlockEntity> ReactorType { get; private set; }
    internal static BlockEntityType<DebrisBlockEntity> DebrisType { get; private set; }

    internal static void Register()
    {
        Reactor = BuildingBlocks.Add("carminite_reactor", new ReactorBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.Sand).Strength(ReactorHardness, ReactorResistance)
                .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).BreakByHand(false));
        Debris = TwilightRegistry.AddBlock("reactor_debris", new DebrisBlock(),
            ArcBlockSettings.Of(Material.Stone).Strength(DebrisHardness, FilledResistance)
                .Sounds(SoundType.AncientDebris).NonOpaque());
        FakeGold = AddFake("fake_gold");
        FakeDiamond = AddFake("fake_diamond");
        ReactorType = TwilightRegistry.AddType("tower_reactor", () => new ReactorBlockEntity(), Reactor);
        DebrisType = TwilightRegistry.AddType("reactor_debris", () => new DebrisBlockEntity(), Debris);
    }

    private static Block AddFake(string name)
    {
        return TwilightRegistry.AddBlock(name, new Block(Material.Metal),
            ArcBlockSettings.Of(Material.Metal).Strength(FakeHardness, FilledResistance).Sounds(SoundType.Metal));
    }
}

using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ArcTwilightForest.Materials;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Tower;

internal static class TwilightDevices
{
    private const float DoorHardness = 10.0f;
    private const float DoorResistance = 35.0f;
    private const float DeviceResistance = 6.0f;
    private const float Unbreakable = -1.0f;
    private const float FixedResistance = 6000000.0f;
    private const float FilledResistance = 2000.0f;
    private const float BuiltHardness = 50.0f;
    private const float AntibuiltHardness = 0.3f;
    private const int VanishingGlow = 4;
    private const int AntibuilderGlow = 10;

    internal static Block Built { get; private set; }
    internal static Block Antibuilt { get; private set; }
    internal static Item TowerKey { get; private set; }
    internal static BlockEntityType<BuilderBlockEntity> BuilderType { get; private set; }
    internal static BlockEntityType<AntibuilderBlockEntity> AntibuilderType { get; private set; }
    internal static Block[] All { get; private set; }

    internal static void Register()
    {
        Block reappearing = BuildingBlocks.Add("reappearing_block", new ReappearingBlock(),
            MakeSettings(DoorHardness, DoorResistance).BreakByTool(ArcToolTags.Axes).BreakByHand(false));
        Block vanishing = BuildingBlocks.Add("vanishing_block", new VanishingBlock(VanishingGlow),
            MakeSettings(DoorHardness, DoorResistance));
        Block fixedVanishing = TwilightRegistry.AddBlock("unbreakable_vanishing_block",
            new VanishingBlock(VanishingGlow), MakeSettings(Unbreakable, FixedResistance));
        Block locked = BuildingBlocks.Add("locked_vanishing_block", new LockedVanishingBlock(),
            MakeSettings(Unbreakable, FilledResistance));
        Block builder = BuildingBlocks.Add("carminite_builder", new BuilderBlock(),
            MakeSettings(DoorHardness, DeviceResistance).BreakByTool(ArcToolTags.Axes).BreakByHand(false));
        Built = TwilightRegistry.AddBlock("built_block", new BuiltBlock(),
            MakeSettings(BuiltHardness, FilledResistance).NonOpaque());
        Block antibuilder = BuildingBlocks.Add("antibuilder", new AntibuilderBlock(),
            MakeSettings(DoorHardness, DeviceResistance).Luminance(AntibuilderGlow));
        Antibuilt = TwilightRegistry.AddBlock("antibuilt_block", new Block(Material.Wood),
            MakeSettings(AntibuiltHardness, FilledResistance).NonOpaque());
        BuilderType = TwilightRegistry.AddType("tower_builder", () => new BuilderBlockEntity(), builder);
        AntibuilderType = TwilightRegistry.AddType("antibuilder", () => new AntibuilderBlockEntity(), antibuilder);
        TowerKey = TwilightRegistry.AddItem("tower_key", new ArcItemSettings().Fireproof().Apply(new UncommonItem()),
            TwilightShelves.Items);
        All = new[] { reappearing, vanishing, fixedVanishing, locked, builder, Built, antibuilder, Antibuilt };
    }

    private static ArcBlockSettings MakeSettings(float hardness, float resistance)
    {
        return ArcBlockSettings.Of(Material.Wood, MaterialColor.Sand).Strength(hardness, resistance)
            .Sounds(SoundType.Wood);
    }
}

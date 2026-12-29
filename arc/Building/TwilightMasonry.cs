using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Items;

namespace ArcTwilightForest.Building;

internal static class TwilightMasonry
{
    private const int StoneLevel = 1;
    private const int DiamondLevel = 3;
    private const float StoneHardness = 1.5f;
    private const float StoneResistance = 6.0f;
    private const float AncientHardness = 100.0f;
    private const float MazestoneResistance = 5.0f;
    private const float CastleResistance = 50.0f;
    private const float DeadrockResistance = 6000000.0f;
    private const float TowerwoodHardness = 40.0f;
    private const float AuroraHardness = 2.0f;
    private const float StalkResistance = 3.0f;
    private const float CinderHardness = 1.0f;

    internal static Block HugeStalk { get; private set; }
    internal static Block WeatheredDeadrock { get; private set; }
    internal static Block CastleBrick { get; private set; }
    internal static Block PinkRunes { get; private set; }
    internal static Block YellowRunes { get; private set; }
    internal static Block BlueRunes { get; private set; }
    internal static Block VioletRunes { get; private set; }

    internal static void Register()
    {
        RegisterPillars();
        RegisterNagastone();
        RegisterMazestone();
        RegisterUnderbrick();
        RegisterTowerwood();
        RegisterAurora();
        RegisterDeadrock();
        RegisterCastle();
        RegisterTrollCave();
    }

    private static void RegisterPillars()
    {
        ArcBlockSettings stone = Quarried(MaterialColor.Stone, StoneHardness, StoneResistance);
        BuildingBlocks.AddPillar("twisted_stone", stone);
        BuildingBlocks.AddPillar("bold_stone_pillar", stone);
        BuildingBlocks.AddPillar("terrorcotta_arcs", stone);
        BuildingBlocks.Add("terrorcotta_curves", new GlazedTerracottaBlock(DyeColor.White), stone);
        BuildingBlocks.Add("terrorcotta_lines", new LinedTerrorcottaBlock(), stone);
    }

    private static void RegisterNagastone()
    {
        ArcBlockSettings stone = Quarried(MaterialColor.Stone, StoneHardness, StoneResistance);
        BuildingBlocks.Add("nagastone_head", new NagastoneHeadBlock(), stone);
        BuildingBlocks.Add("nagastone", new NagastoneBlock(), stone);
        foreach (string age in new[] { "", "mossy_", "cracked_" })
        {
            Block etched = BuildingBlocks.Add(age + "etched_nagastone", new EtchedNagastoneBlock(), stone);
            BuildingBlocks.Add(age + "nagastone_pillar", new ReversiblePillarBlock(), stone);
            BuildingBlocks.AddStairs(age + "nagastone_stairs_left", etched, stone);
            BuildingBlocks.AddStairs(age + "nagastone_stairs_right", etched, stone);
        }
    }

    private static void RegisterMazestone()
    {
        ArcBlockSettings stone = Ancient(MaterialColor.Stone, MazestoneResistance);
        foreach (string name in new[]
                 {
                     "mazestone", "mazestone_brick", "cut_mazestone", "decorative_mazestone", "cracked_mazestone",
                     "mossy_mazestone", "mazestone_mosaic", "mazestone_border"
                 })
            BuildingBlocks.AddCube(name, stone);
    }

    private static void RegisterUnderbrick()
    {
        ArcBlockSettings brick = ArcBlockSettings.Of(Material.Stone, MaterialColor.Wood)
            .Strength(StoneHardness, StoneResistance).Sounds(SoundType.NetherBricks)
            .BreakByTool(ArcToolTags.Pickaxes, StoneLevel).BreakByHand(false);
        foreach (string name in new[] { "underbrick", "mossy_underbrick", "cracked_underbrick", "underbrick_floor" })
            BuildingBlocks.AddCube(name, brick);
    }

    private static void RegisterTowerwood()
    {
        ArcBlockSettings wood = ArcBlockSettings.Of(Material.Wood, MaterialColor.ColorOrange)
            .Strength(TowerwoodHardness, StoneResistance).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes);
        foreach (string name in new[] { "towerwood", "encased_towerwood", "cracked_towerwood", "mossy_towerwood" })
            BuildingBlocks.AddCube(name, wood);
    }

    private static void RegisterAurora()
    {
        ArcBlockSettings ice = Quarried(MaterialColor.Ice, AuroraHardness, StoneResistance);
        BuildingBlocks.AddPillar("aurora_pillar", ice);
        BuildingBlocks.AddSlab("aurora_slab", Material.Stone, MaterialColor.Ice, ice);
    }

    private static void RegisterDeadrock()
    {
        ArcBlockSettings rock = Ancient(MaterialColor.Stone, DeadrockResistance);
        BuildingBlocks.AddCube("deadrock", rock);
        BuildingBlocks.AddCube("cracked_deadrock", rock);
        WeatheredDeadrock = BuildingBlocks.AddCube("weathered_deadrock", rock);
    }

    private static void RegisterCastle()
    {
        ArcBlockSettings brick = Ancient(MaterialColor.Quartz, CastleResistance).Sounds(SoundType.NetherBricks);
        CastleBrick = BuildingBlocks.AddCube("castle_brick", brick);
        Block worn = BuildingBlocks.AddCube("worn_castle_brick", brick);
        Block cracked = BuildingBlocks.AddCube("cracked_castle_brick", brick);
        Block mossy = BuildingBlocks.AddCube("mossy_castle_brick", brick);
        BuildingBlocks.AddCube("thick_castle_brick", brick);
        BuildingBlocks.AddCube("castle_roof_tile", brick);
        BuildingBlocks.AddStairs("castle_brick_stairs", CastleBrick, brick);
        BuildingBlocks.AddStairs("worn_castle_brick_stairs", worn, brick);
        BuildingBlocks.AddStairs("cracked_castle_brick_stairs", cracked, brick);
        BuildingBlocks.AddStairs("mossy_castle_brick_stairs", mossy, brick);
        foreach (string style in new[] { "encased_castle_brick", "bold_castle_brick" })
        {
            Block pillar = BuildingBlocks.AddPillar(style + "_pillar", brick);
            BuildingBlocks.AddCube(style + "_tile", brick);
            BuildingBlocks.AddStairs(style + "_stairs", pillar, brick);
        }

        PinkRunes = BuildingBlocks.AddCube("pink_castle_rune_brick", brick);
        YellowRunes = BuildingBlocks.AddCube("yellow_castle_rune_brick", brick);
        BlueRunes = BuildingBlocks.AddCube("blue_castle_rune_brick", brick);
        VioletRunes = BuildingBlocks.AddCube("violet_castle_rune_brick", brick);
    }

    private static void RegisterTrollCave()
    {
        HugeStalk = BuildingBlocks.AddPillar("huge_stalk", ArcBlockSettings.Of(Material.Wood, MaterialColor.Plant)
            .Strength(StoneHardness, StalkResistance).Sounds(SoundType.Stem).BreakByTool(ArcToolTags.Axes));
        ArcBlockSettings cinder = ArcBlockSettings.Of(Material.Wood, MaterialColor.ColorGrey)
            .Strength(CinderHardness).BreakByTool(ArcToolTags.Axes);
        BuildingBlocks.AddPillar("cinder_log", cinder);
        BuildingBlocks.AddCube("cinder_wood", cinder);
    }

    private static ArcBlockSettings Ancient(MaterialColor color, float resistance)
    {
        return ArcBlockSettings.Of(Material.Stone, color).Strength(AncientHardness, resistance)
            .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes, DiamondLevel).BreakByHand(false);
    }

    private static ArcBlockSettings Quarried(MaterialColor color, float hardness, float resistance)
    {
        return ArcBlockSettings.Of(Material.Stone, color).Strength(hardness, resistance)
            .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false);
    }
}

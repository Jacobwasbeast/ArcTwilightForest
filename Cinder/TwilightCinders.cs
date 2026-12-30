using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Cinder;

internal static class TwilightCinders
{
    private const float LogHardness = 1.0f;
    private const float FurnaceHardness = 7.0f;

    internal static Block Log { get; private set; }
    internal static BlockEntityType<CinderFurnaceEntity> FurnaceType { get; private set; }

    internal static void Register()
    {
        ArcBlockSettings wood = ArcBlockSettings.Of(Material.Wood, MaterialColor.ColorGrey).Strength(LogHardness)
            .BreakByTool(ArcToolTags.Axes);
        Log = BuildingBlocks.AddPillar("cinder_log", wood);
        BuildingBlocks.AddCube("cinder_wood", wood);
        ArcBlockSettings stone = ArcBlockSettings.Of(Material.Stone, MaterialColor.Wood).Strength(FurnaceHardness)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false);
        Block furnace = BuildingBlocks.Add("cinder_furnace", new CinderFurnaceBlock(), stone);
        FurnaceType = TwilightRegistry.AddType("cinder_furnace", () => new CinderFurnaceEntity(), furnace);
    }
}

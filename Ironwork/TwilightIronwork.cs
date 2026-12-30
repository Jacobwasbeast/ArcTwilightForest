using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Ironwork;

internal static class TwilightIronwork
{
    private const float LadderHardness = 5.0f;
    private const float LadderResistance = 6.0f;
    private const float FenceHardness = 8.0f;
    private const float FenceResistance = 20.0f;

    internal static IronLadderBlock Ladder { get; private set; }
    internal static WroughtIronFenceBlock Fence { get; private set; }

    internal static void Register()
    {
        Ladder = BuildingBlocks.Add("iron_ladder", new IronLadderBlock(),
            MakeSettings(Material.Decoration).Strength(LadderHardness, LadderResistance));
        var fence = new WroughtIronFenceBlock();
        Fence = BuildingBlocks.Add("wrought_iron_fence", fence, new WroughtIronFenceItem(fence),
            MakeSettings(Material.Metal).Strength(FenceHardness, FenceResistance));
    }

    private static ArcBlockSettings MakeSettings(Material material)
    {
        return ArcBlockSettings.Of(material).Sounds(SoundType.Metal).NonOpaque().BreakByTool(ArcToolTags.Pickaxes)
            .BreakByHand(false);
    }
}

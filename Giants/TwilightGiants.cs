using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Giants;

internal static class TwilightGiants
{
    private const int Volume = GiantBlock.Size * GiantBlock.Size * GiantBlock.Size;
    private const float RockHardness = 2.0f * Volume;
    private const float CobbleResistance = 50.0f;
    private const float LogResistance = 30.0f;
    private const float LeafHardness = 0.2f * Volume;
    private const float LeafResistance = 15.0f;
    private const float ObsidianHardness = 50.0f * Volume * Volume;
    private const float ObsidianResistance = 2000.0f * Volume * Volume;
    private const int DiamondLevel = 3;

    internal static Block Cobblestone { get; private set; }
    internal static Block Log { get; private set; }
    internal static Block Leaves { get; private set; }
    internal static Block Obsidian { get; private set; }

    internal static void Register()
    {
        Cobblestone = BuildingBlocks.Add("giant_cobblestone", new GiantBlock(Material.Stone),
            ArcBlockSettings.Of(Material.Stone).Strength(RockHardness, CobbleResistance).Sounds(SoundType.Stone)
                .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
        Log = BuildingBlocks.Add("giant_log", new GiantBlock(Material.Wood),
            ArcBlockSettings.Of(Material.Wood).Strength(RockHardness, LogResistance).Sounds(SoundType.Wood)
                .BreakByTool(ArcToolTags.Axes).BreakByHand(false));
        Leaves = BuildingBlocks.Add("giant_leaves", new GiantLeafBlock(),
            ArcBlockSettings.Of(Material.Leaves).Strength(LeafHardness, LeafResistance).Sounds(SoundType.Grass)
                .NonOpaque());
        Obsidian = BuildingBlocks.Add("giant_obsidian", new GiantBlock(Material.Stone),
            ArcBlockSettings.Of(Material.Stone, MaterialColor.ColorBlack)
                .Strength(ObsidianHardness, ObsidianResistance).Sounds(SoundType.Stone)
                .BreakByTool(ArcToolTags.Pickaxes, DiamondLevel).BreakByHand(false));
    }

    internal static Block FindGiant(Block small)
    {
        if (small == Blocks.Cobblestone)
            return Cobblestone;
        if (small == Blocks.OakLog)
            return Log;
        if (small == Blocks.OakLeaves)
            return Leaves;
        return small == Blocks.Obsidian ? Obsidian : null;
    }
}

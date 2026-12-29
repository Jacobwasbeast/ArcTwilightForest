using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class LabyrinthBlocks
{
    private const float MossyShare = 0.2f;
    private const float CrackedShare = 0.5f;

    private static readonly BlockState s_mossy = Find("mossy_mazestone");
    private static readonly BlockState s_cracked = Find("cracked_mazestone");

    internal static BlockState Plain { get; } = Find("mazestone");
    internal static BlockState Brick { get; } = Find("mazestone_brick");
    internal static BlockState Cut { get; } = Find("cut_mazestone");
    internal static BlockState Decorative { get; } = Find("decorative_mazestone");
    internal static BlockState Mosaic { get; } = Find("mazestone_mosaic");
    internal static BlockState Border { get; } = Find("mazestone_border");
    internal static BlockState RootStrand { get; } = Find("root_strand");
    internal static BlockState Fence => GameBlocks.OakFence.DefaultBlockState;
    internal static BlockState Bars => GameBlocks.IronBars.DefaultBlockState;
    internal static BlockState Tnt => GameBlocks.Tnt.DefaultBlockState;

    internal static BlockState PickWall(Random random)
    {
        float roll = random.NextFloat();
        if (roll < MossyShare)
            return s_mossy;
        return roll < CrackedShare ? s_cracked : Brick;
    }

    internal static BlockState MakeStair(Direction facing, bool isUpsideDown = false) =>
        GameBlocks.OakStairs.DefaultBlockState.SetValue(StairBlock.Facing, facing)
            .SetValue(StairBlock.Half, isUpsideDown ? StairBlockHalf.Top : StairBlockHalf.Bottom);

    internal static BlockState MakeTorch(Direction facing) =>
        GameBlocks.WallTorch.DefaultBlockState.SetValue(HorizontalDirectionalBlock.FacingProperty, facing);

    private static BlockState Find(string name) => TwilightRegistry.FindBlock(name).DefaultBlockState;
}

using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal static class StrongholdBlocks
{
    private const float CrackedShare = 0.2f;
    private const float MossyShare = 0.5f;
    private const float InfestedShare = 0.55f;

    private static readonly BlockState s_cracked = Find("cracked_underbrick");
    private static readonly BlockState s_mossy = Find("mossy_underbrick");

    internal static BlockState Underbrick { get; } = Find("underbrick");
    internal static BlockState Shield { get; } = Find("stronghold_shield");
    internal static BlockState Fence => GameBlocks.CobblestoneWall.DefaultBlockState;
    internal static BlockState Pillar => GameBlocks.MossyStoneBricks.DefaultBlockState;
    internal static BlockState Bars => GameBlocks.IronBars.DefaultBlockState;

    internal static BlockState MakeStair(Direction facing, bool isUpsideDown = false) =>
        MakeStair(GameBlocks.StoneBrickStairs, facing, isUpsideDown);

    internal static BlockState MakeStair(Block stairs, Direction facing, bool isUpsideDown = false) =>
        stairs.DefaultBlockState.SetValue(StairBlock.Facing, facing)
            .SetValue(StairBlock.Half, isUpsideDown ? StairBlockHalf.Top : StairBlockHalf.Bottom);

    internal static BlockState PickWall(Random random)
    {
        float roll = random.NextFloat();
        if (roll < CrackedShare)
            return s_cracked;
        return roll < MossyShare ? s_mossy : Underbrick;
    }

    internal static BlockState PickFloor(Random random)
    {
        float roll = random.NextFloat();
        if (roll < CrackedShare)
            return GameBlocks.CrackedStoneBricks.DefaultBlockState;
        if (roll < MossyShare)
            return GameBlocks.MossyStoneBricks.DefaultBlockState;
        return roll < InfestedShare
            ? GameBlocks.InfestedStoneBricks.DefaultBlockState
            : GameBlocks.StoneBricks.DefaultBlockState;
    }

    internal static bool IsMasonry(Block block)
    {
        return block == Underbrick.GetBlock() || block == s_cracked.GetBlock() || block == s_mossy.GetBlock() ||
               block == GameBlocks.StoneBricks || block == GameBlocks.CrackedStoneBricks ||
               block == GameBlocks.MossyStoneBricks || block == GameBlocks.InfestedStoneBricks;
    }

    private static BlockState Find(string name) => TwilightRegistry.FindBlock(name).DefaultBlockState;
}

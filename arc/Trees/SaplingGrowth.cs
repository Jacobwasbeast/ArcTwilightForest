using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees;

internal sealed class SaplingGrowth
{
    private const float RareChance = 0.1f;

    internal Feature Single { get; init; }
    internal Feature RareSingle { get; init; }
    internal Feature Mega { get; init; }
    internal Feature RareMega { get; init; }

    internal bool Grow(Level level, BlockPos pos, BlockState sapling, Random random)
    {
        Feature mega = Pick(Mega, RareMega, random);
        if (mega != null && FindSquare(level, pos, sapling.GetBlock(), out BlockPos corner))
            return GrowFrom(level, corner, sapling, random, mega, 2);
        Feature single = Pick(Single, RareSingle, random);
        return single != null && GrowFrom(level, pos, sapling, random, single, 1);
    }

    private static Feature Pick(Feature common, Feature rare, Random random)
    {
        return rare != null && random.NextFloat() < RareChance ? rare : common;
    }

    private static bool FindSquare(Level level, BlockPos pos, Block sapling, out BlockPos corner)
    {
        for (int x = 0; x >= -1; --x)
        {
            for (int z = 0; z >= -1; --z)
            {
                corner = pos.Offset(x, 0, z);
                if (IsSquare(level, corner, sapling))
                    return true;
            }
        }

        corner = pos;
        return false;
    }

    private static bool IsSquare(Level level, BlockPos corner, Block sapling)
    {
        return level.GetBlockState(corner).GetBlock() == sapling &&
               level.GetBlockState(corner.East()).GetBlock() == sapling &&
               level.GetBlockState(corner.South()).GetBlock() == sapling &&
               level.GetBlockState(corner.East().South()).GetBlock() == sapling;
    }

    private static bool GrowFrom(Level level, BlockPos corner, BlockState sapling, Random random, Feature tree,
        int width)
    {
        Fill(level, corner, GameBlocks.Air.DefaultBlockState, width);
        if (tree.Place(level, random, corner))
        {
            ShowRemoved(level, corner, sapling, width);
            return true;
        }

        Fill(level, corner, sapling, width);
        return false;
    }

    private static void ShowRemoved(Level level, BlockPos corner, BlockState sapling, int width)
    {
        for (int x = 0; x < width; ++x)
        {
            for (int z = 0; z < width; ++z)
            {
                BlockPos pos = corner.Offset(x, 0, z);
                BlockState state = level.GetBlockState(pos);
                if (state.GetMaterial() == Material.Air)
                    level.SendBlockUpdated(pos, sapling, state, Block.UpdateClients, true);
            }
        }
    }

    private static void Fill(Level level, BlockPos corner, BlockState state, int width)
    {
        for (int x = 0; x < width; ++x)
        {
            for (int z = 0; z < width; ++z)
                level.SetBlock(corner.Offset(x, 0, z), state, Block.UpdateInvisible, false);
        }
    }
}

using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Reactor;

internal static class ReactorCore
{
    private const int CubeSize = 3;
    private const int CubeVolume = CubeSize * CubeSize * CubeSize;

    internal static void Build(Level level, BlockPos pos)
    {
        for (int i = 0; i < CubeVolume; ++i)
        {
            BlockPos near = At(pos, i);
            if (near == pos || ReactorBlast.IsImmune(level, near, level.GetBlockState(near)))
                continue;
            int offsets = Math.Abs(near.X - pos.X) + Math.Abs(near.Y - pos.Y) + Math.Abs(near.Z - pos.Z);
            Block block = offsets == 2 ? TwilightReactor.FakeGold : TwilightReactor.FakeDiamond;
            level.SetBlock(near, block.DefaultBlockState, Block.UpdateClients, false);
        }
    }

    internal static void Clear(Level level, BlockPos pos)
    {
        for (int i = 0; i < CubeVolume; ++i)
        {
            BlockPos near = At(pos, i);
            Block block = level.GetBlock(near);
            if (block == TwilightReactor.FakeGold || block == TwilightReactor.FakeDiamond)
                level.DestroyBlock(near, false);
        }
    }

    private static BlockPos At(BlockPos center, int index)
    {
        return center.Offset(index / (CubeSize * CubeSize) - 1, index / CubeSize % CubeSize - 1, index % CubeSize - 1);
    }
}

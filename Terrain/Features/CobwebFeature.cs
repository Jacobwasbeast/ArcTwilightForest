using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class CobwebFeature : Feature
{
    internal CobwebFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int start = origin.Y + random.NextInt(Level.MaxBuildHeight - origin.Y);
        for (int y = start; y > origin.Y; --y)
        {
            var pos = new BlockPos(origin.X, y, origin.Z);
            BlockState state = level.GetBlockState(pos);
            bool isLeaves = state.GetMaterial() == Material.Leaves;
            if (!isLeaves && !TreeSpace.IsLog(state) || !level.IsEmptyBlock(pos.Below()))
                continue;
            ForestEdits.Set(level, isLeaves && random.NextBoolean() ? pos : pos.Below(),
                GameBlocks.Cobweb.DefaultBlockState);
            return true;
        }

        return false;
    }
}

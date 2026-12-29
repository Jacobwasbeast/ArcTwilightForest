using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class MyceliumFeature : Feature
{
    private const int Smallest = 4;
    private const int Sizes = 3;
    private const int Reach = 3;

    internal MyceliumFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int radius = Smallest + random.NextInt(Sizes);
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                for (int y = -Reach; y <= Reach && x * x + z * z <= radius * radius; ++y)
                {
                    BlockPos pos = origin.Offset(x, y, z);
                    if (level.GetBlock(pos) == GameBlocks.GrassBlock &&
                        TreeSpace.IsOpen(level.GetBlockState(pos.Above())))
                        ForestEdits.Set(level, pos, GameBlocks.Mycelium.DefaultBlockState);
                }
            }
        }

        return true;
    }
}

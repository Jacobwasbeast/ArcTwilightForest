using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class OnDirtFeature : Feature
{
    private readonly Feature _tree;

    internal OnDirtFeature(Feature tree) : base(false) => _tree = tree;

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        for (int i = 0; i < 4; ++i)
        {
            BlockPos ground = origin.Offset(i % 2, -1, i / 2);
            if (level.GetBlock(ground) == GameBlocks.SnowBlock)
                ForestEdits.Set(level, ground, GameBlocks.Dirt.DefaultBlockState);
        }

        return _tree.Place(level, random, origin);
    }
}

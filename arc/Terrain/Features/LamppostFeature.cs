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

internal sealed class LamppostFeature : Feature
{
    private const int Heights = 4;

    private readonly BlockState _lamp;

    internal LamppostFeature(BlockState lamp) : base(false) => _lamp = lamp;

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (level.GetBlock(origin.Below()) != GameBlocks.GrassBlock)
            return false;
        int height = 1 + random.NextInt(Heights);
        for (int y = 0; y <= height; ++y)
        {
            if (!TreeSpace.IsOpen(level.GetBlockState(origin.Above(y))))
                return false;
        }

        BlockState post = TwilightRegistry.FindBlock("canopy_fence").DefaultBlockState;
        for (int y = 0; y < height; ++y)
            ForestEdits.Set(level, origin.Above(y), post);
        BlockState lamp = _lamp.GetBlock() is HorizontalDirectionalBlock
            ? _lamp.SetValue(HorizontalDirectionalBlock.Facing, DirectionPlane.Horizontal.GetRandomDirection(random))
            : _lamp;
        ForestEdits.Set(level, origin.Above(height), lamp);
        return true;
    }
}

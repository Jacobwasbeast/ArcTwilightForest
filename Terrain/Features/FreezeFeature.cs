using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class FreezeFeature : Feature
{
    private const int Width = 16;

    internal FreezeFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        for (int i = 0; i < Width * Width; ++i)
        {
            BlockPos top = level.GetTopRainBlockPos(origin.Offset(i % Width, 0, i / Width));
            if (level.ShouldFreezeIgnoreNeighbors(top.Below()))
                ForestEdits.Set(level, top.Below(), GameBlocks.Ice.DefaultBlockState);
            LevelSnow.TryToPlaceTopSnow(level, top, true, true);
        }

        return true;
    }
}

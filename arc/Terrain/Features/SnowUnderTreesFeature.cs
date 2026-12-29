using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class SnowUnderTreesFeature : Feature
{
    private const int Width = 16;

    internal SnowUnderTreesFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        for (int i = 0; i < Width * Width; ++i)
        {
            int x = origin.X + i % Width;
            int z = origin.Z + i / Width;
            BlockPos top = ForestSurface.FindFloor(level, x, z);
            if (level.GetBlockState(top.Below()).GetMaterial() != Material.Leaves)
                continue;
            BlockPos ground = ForestSurface.FindTerrain(level, x, z);
            if (level.IsEmptyBlock(ground) && GameBlocks.Snow.MayPlace(level, ground))
                ForestEdits.Set(level, ground, GameBlocks.Snow.DefaultBlockState);
        }

        return true;
    }
}

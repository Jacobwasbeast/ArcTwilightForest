using ArcTwilightForest.Plants;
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

internal sealed class LeafPileFeature : Feature
{
    private const int FloatingWidth = 5;
    private const int Reach = 2;
    private const int Heights = 6;

    internal LeafPileFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (!CanLie(level, origin))
            return false;
        if (level.GetBlock(origin.Below()) == GameBlocks.Water)
        {
            for (int i = 0; i < FloatingWidth * FloatingWidth; ++i)
            {
                if (random.NextInt(3) == 0)
                    Drop(level, origin.Offset(i / FloatingWidth, Reach, i % FloatingWidth), Reach * 2, 1);
            }

            return true;
        }

        int height = random.NextInt(Heights) + 1;
        Drop(level, origin, 0, height);
        for (int radius = 0; radius < height; ++radius)
        {
            PlaceRing(level, random, origin, radius, height - radius - 1);
            if (random.NextInt(3) == 0)
                ++radius;
        }

        return true;
    }

    private static void PlaceRing(Level level, Random random, BlockPos origin, int radius, int height)
    {
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                if (x * x + z * z > radius * radius)
                    continue;
                int layers = height - random.NextInt(3);
                if (layers > 0)
                    Drop(level, origin.Offset(x, 0, z), Reach, layers);
            }
        }
    }

    private static void Drop(Level level, BlockPos pos, int distance, int layers)
    {
        for (int i = 0; i <= distance; ++i, pos = pos.Below())
        {
            if (!CanLie(level, pos))
                continue;
            if (TwilightPlants.FallenLeaves.MayPlace(level, pos))
                ForestEdits.Set(level, pos,
                    TwilightPlants.FallenLeaves.DefaultBlockState.SetValue(FallenLeavesBlock.Layers, layers));
            return;
        }
    }

    private static bool CanLie(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        BlockState below = level.GetBlockState(pos.Below());
        return state.GetBlock() != TwilightPlants.FallenLeaves && TreeSpace.IsOpen(state) &&
               !state.GetMaterial().IsLiquid() &&
               (TreeSpace.IsSoil(below) || below.GetMaterial() == Material.Water);
    }
}

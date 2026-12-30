using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Decoration;

internal sealed class ForestPlacement
{
    private const int Width = 16;
    private const int AnyDepth = int.MaxValue;
    private const float UsualExtraChance = 0.1f;

    internal Feature Feature { get; init; }
    internal ForestSpot Spot { get; init; } = ForestSpot.Terrain;
    internal int Rarity { get; init; } = 1;
    internal int Count { get; init; } = 1;
    internal int Extra { get; init; }
    internal float ExtraChance { get; init; } = UsualExtraChance;
    internal int Repeats { get; init; } = 1;
    internal float Chance { get; init; } = 1.0f;
    internal int Lowest { get; init; }
    internal int Highest { get; init; }
    internal int DeepestWater { get; init; } = AnyDepth;
    internal bool StartsAtCorner { get; init; }
    internal bool CoversChunk { get; init; }
    internal Func<BlockState, bool> Ground { get; init; }
    internal LandUse Use { get; init; }
    internal int Margin { get; init; }
    internal bool AllowsLichTower { get; init; }

    internal void Place(Level level, Random random, BlockPos corner, TwilightBiomeSource biomes, uint kinds,
        IReadOnlyList<LandmarkPlan> landmarks)
    {
        if (Rarity > 1 && random.NextInt(Rarity) != 0)
            return;
        int count = CoversChunk ? Width * Width : Count;
        if (Extra > 0 && random.NextFloat() < ExtraChance)
            count += Extra;
        int layer = 0;
        bool isGoing;
        do
        {
            isGoing = false;
            for (int i = 0; i < count; ++i)
            {
                int x = corner.X + PickOffset(random, i % Width);
                int z = corner.Z + PickOffset(random, i / Width);
                if (Chance < 1.0f && random.NextFloat() >= Chance || !IsIn(biomes.GetKind(x, z), kinds) ||
                    !FindSpot(level, random, x, z, layer, out BlockPos pos))
                    continue;
                isGoing = Spot == ForestSpot.Layers;
                if (!IsFit(level, pos) || IsRefused(landmarks, pos))
                    continue;
                for (int repeat = 0; repeat < Repeats; ++repeat)
                    Feature.Place(level, random, pos);
            }

            ++layer;
        } while (isGoing);
    }

    internal static bool IsIn(ForestBiome kind, uint kinds) => (kinds >> (int)kind & 1) != 0;

    private int PickOffset(Random random, int step)
    {
        if (CoversChunk)
            return step;
        return StartsAtCorner ? 0 : random.NextInt(Width);
    }

    private bool IsFit(Level level, BlockPos pos)
    {
        if (DeepestWater != AnyDepth && IsTooDeep(level, pos))
            return false;
        return Ground == null || Ground(level.GetBlockState(pos.Below()));
    }

    private bool IsRefused(IReadOnlyList<LandmarkPlan> landmarks, BlockPos pos)
    {
        if (Use == LandUse.None)
            return false;
        foreach (LandmarkPlan plan in landmarks)
        {
            if (plan.Refuses(Use, pos, Margin) && !(AllowsLichTower && plan.Style.IsLichTower))
                return true;
        }

        return false;
    }

    private bool IsTooDeep(Level level, BlockPos pos)
    {
        BlockPos water = Spot == ForestSpot.Top ? pos.Below(DeepestWater + 1) : pos.Above(DeepestWater);
        return level.GetBlockState(water).GetMaterial().IsLiquid();
    }

    private bool FindSpot(Level level, Random random, int x, int z, int layer, out BlockPos pos)
    {
        switch (Spot)
        {
            case ForestSpot.Floor:
                pos = ForestSurface.FindFloor(level, x, z);
                break;
            case ForestSpot.Top:
                pos = ForestSurface.FindTop(level, x, z);
                break;
            case ForestSpot.Depth:
                pos = new BlockPos(x, Lowest + random.NextInt(Highest - Lowest + 1), z);
                break;
            case ForestSpot.MiddleDepth:
                int half = (Highest - Lowest) / 2;
                pos = new BlockPos(x, Lowest + random.NextInt(half + 1) + random.NextInt(half + 1), z);
                break;
            case ForestSpot.Layers:
                return FindLayer(level, x, z, layer, out pos);
            default:
                pos = ForestSurface.FindTerrain(level, x, z);
                break;
        }

        return pos.Y is > 0 and < Level.MaxBuildHeight;
    }

    private static bool FindLayer(Level level, int x, int z, int layer, out BlockPos pos)
    {
        pos = ForestSurface.FindTop(level, x, z);
        bool isOpen = IsOpen(level.GetBlockState(pos));
        for (; pos.Y > 1; pos = pos.Below())
        {
            bool isBelowOpen = IsOpen(level.GetBlockState(pos.Below()));
            if (isOpen && !isBelowOpen && layer-- == 0)
                return true;
            isOpen = isBelowOpen;
        }

        return false;
    }

    private static bool IsOpen(BlockState state)
    {
        return state.GetMaterial() == Material.Air || state.GetMaterial().IsLiquid();
    }
}

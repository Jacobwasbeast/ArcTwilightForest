using System;
using Arc.Api.Tags;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Giants;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Ruins;

internal static class RuinGround
{
    private const double RoughestSquared = 4.0;

    private static readonly Tag<Block> s_clouds = TagRegistry.Block(TwilightRegistry.Id("clouds"));

    internal static bool TryLevel(Level level, int x, int z, BlockPos size, bool allowsPlants, out int floor)
    {
        floor = 0;
        int count = size.X * size.Z;
        int highest = 0;
        double sum = 0.0;
        double squares = 0.0;
        for (int i = 0; i < count; ++i)
        {
            if (!TryFindGround(level, x + i % size.X, z + i / size.X, out int y))
                return false;
            highest = Math.Max(highest, y);
            sum += y;
            squares += (double)y * y;
        }

        double mean = sum / count;
        if (squares / count - mean * mean > RoughestSquared)
            return false;
        floor = (int)(mean + 0.5);
        return IsClear(level, new BlockPos(x, highest + 1, z), new BlockPos(x, floor, z).Offset(size), allowsPlants);
    }

    private static bool TryFindGround(Level level, int x, int z, out int y)
    {
        for (y = level.GetHeightmapHeight(x, z); y >= TerrainHeights.SeaLevel; --y)
        {
            BlockState state = level.GetBlockState(new BlockPos(x, y, z));
            Material material = state.GetMaterial();
            if (material.IsLiquid() || IsUnfit(state.GetBlock()))
                return false;
            if (material.IsSolid() && material != Material.Leaves)
                return true;
        }

        return false;
    }

    private static bool IsUnfit(Block block) => block == GameBlocks.Bedrock || block is GiantBlock ||
                                                block == TwilightRegistry.FindBlock("hardened_dark_leaves") ||
                                                s_clouds.Contains(block);

    private static bool IsClear(Level level, BlockPos low, BlockPos high, bool allowsPlants)
    {
        foreach (BlockPos pos in BlockBox.Each(low, high))
        {
            Material material = level.GetBlockState(pos).GetMaterial();
            if (material != Material.Air && !material.IsReplaceable() && (!allowsPlants || material.IsSolid()))
                return false;
        }

        return true;
    }
}

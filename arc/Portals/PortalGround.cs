using System;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Portals;

internal static class PortalGround
{
    private const int Range = 16;
    private const int ChunksAround = 2;
    private const int Footprint = 4;
    private const int Clearance = 6;

    internal static BlockPos Find(Level level, int x, int z)
    {
        for (int dx = -ChunksAround; dx <= ChunksAround; ++dx)
        {
            for (int dz = -ChunksAround; dz <= ChunksAround; ++dz)
                level.ChunkSource.Create((x >> 4) + dx, (z >> 4) + dz);
        }

        return Search(level, x, z, IsSoil) ?? Search(level, x, z, IsFirm) ??
            new BlockPos(x, Math.Max(level.GetHeightmapHeight(x, z) - 1, level.SeaLevel), z);
    }

    private static BlockPos? Search(Level level, int x, int z, Predicate<BlockState> isGround)
    {
        BlockPos? best = null;
        int bestDistance = int.MaxValue;
        for (int dx = -Range; dx <= Range; ++dx)
        {
            for (int dz = -Range; dz <= Range; ++dz)
            {
                for (int y = level.GetHeightmapHeight(x + dx, z + dz); y > 1; --y)
                {
                    var pos = new BlockPos(x + dx, y, z + dz);
                    if (!level.IsEmptyBlock(pos.Above()) || level.IsEmptyBlock(pos))
                        continue;
                    int rise = y - level.SeaLevel;
                    int distance = dx * dx + dz * dz + rise * rise;
                    if (distance >= bestDistance || !IsClear(level, pos, isGround))
                        continue;
                    bestDistance = distance;
                    best = pos;
                }
            }
        }

        return best;
    }

    private static bool IsClear(Level level, BlockPos corner, Predicate<BlockState> isGround)
    {
        for (int x = -1; x < Footprint - 1; ++x)
        {
            for (int z = -1; z < Footprint - 1; ++z)
            {
                if (!isGround(level.GetBlockState(corner.Offset(x, 0, z))))
                    return false;
                for (int y = 1; y < Clearance; ++y)
                {
                    if (!level.GetBlockState(corner.Offset(x, y, z)).GetMaterial().IsReplaceable())
                        return false;
                }
            }
        }

        return true;
    }

    private static bool IsSoil(BlockState state) => PortalPool.IsEdge(state);

    private static bool IsFirm(BlockState state)
    {
        Material material = state.GetMaterial();
        return material.IsLiquid() || material.IsSolid();
    }
}

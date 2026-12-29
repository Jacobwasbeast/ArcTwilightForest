using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Terrain;

internal static class LandmarkGrid
{
    internal const int RegionChunks = 16;
    private const int HalfRegion = RegionChunks / 2;
    private const int BlocksPerChunk = 16;
    private const int Middle = 8;

    internal static BlockPos GetNearestCenter(int chunkX, int chunkZ)
    {
        int regionX = chunkX + HalfRegion >> 4;
        int regionZ = chunkZ + HalfRegion >> 4;
        long seed = regionX * 3129871L ^ regionZ * 116129781L;
        seed = unchecked(seed * seed * 42317861L + seed * 7L);
        int shiftX = HalfRegion + (int)(seed >> 12 & 3L) - (int)(seed >> 15 & 3L);
        int shiftZ = HalfRegion + (int)(seed >> 18 & 3L) - (int)(seed >> 21 & 3L);
        return new BlockPos(Place(regionX, shiftX), 0, Place(regionZ, shiftZ));
    }

    internal static int CountChunksToCenter(int chunkX, int chunkZ)
    {
        BlockPos center = GetNearestCenter(chunkX, chunkZ);
        return Math.Abs(chunkX - (center.X >> 4)) + Math.Abs(chunkZ - (center.Z >> 4));
    }

    private static int Place(int region, int shift)
    {
        return region >= 0
            ? (region * RegionChunks + shift - HalfRegion) * BlocksPerChunk + Middle
            : (region * RegionChunks + (RegionChunks - shift) - HalfRegion) * BlocksPerChunk + Middle + 1;
    }
}

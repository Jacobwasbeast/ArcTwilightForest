using System;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Scatter;

internal sealed class ScatterRule
{
    private const long SeedStepX = 341873128712L;
    private const long SeedStepZ = 132897987541L;
    private const int LandmarkGap = 80;

    private readonly int _spacing;
    private readonly int _freedom;
    private readonly int _salt;
    private readonly float _chance;
    private readonly ScatterGap[] _gaps;

    internal ScatterRule(LandmarkStyle style, int spacing, int separation, int salt, float chance,
        params ScatterGap[] gaps)
    {
        Style = style;
        _spacing = spacing;
        _freedom = spacing - separation;
        _salt = salt;
        _chance = chance;
        _gaps = gaps;
    }

    internal LandmarkStyle Style { get; }

    internal int FindCell(int chunk) => (int)Math.Floor((double)chunk / _spacing);

    internal bool TryPlace(long seed, int cellX, int cellZ, out int chunkX, out int chunkZ)
    {
        var random = new Random(cellX * SeedStepX + cellZ * SeedStepZ + seed + _salt);
        chunkX = cellX * _spacing + PickOffset(random);
        chunkZ = cellZ * _spacing + PickOffset(random);
        return random.NextFloat() < _chance && IsClearOfLandmarks(chunkX, chunkZ) &&
               IsClearOfOthers(seed, chunkX, chunkZ);
    }

    private int PickOffset(Random random) => (random.NextInt(_freedom) + random.NextInt(_freedom)) / 2;

    private static bool IsClearOfLandmarks(int chunkX, int chunkZ)
    {
        BlockPos center = LandmarkGrid.GetNearestCenter(chunkX, chunkZ);
        return Math.Abs(center.X - (chunkX << 4)) >= LandmarkGap || Math.Abs(center.Z - (chunkZ << 4)) >= LandmarkGap;
    }

    private bool IsClearOfOthers(long seed, int chunkX, int chunkZ)
    {
        foreach (ScatterGap gap in _gaps)
        {
            if (gap.Other.HasPlace(seed, chunkX, chunkZ, gap.Chunks))
                return false;
        }

        return true;
    }

    private bool HasPlace(long seed, int chunkX, int chunkZ, int reach)
    {
        for (int cellX = FindCell(chunkX - reach); cellX <= FindCell(chunkX + reach); ++cellX)
        {
            for (int cellZ = FindCell(chunkZ - reach); cellZ <= FindCell(chunkZ + reach); ++cellZ)
            {
                if (TryPlace(seed, cellX, cellZ, out int x, out int z) && Math.Abs(x - chunkX) <= reach &&
                    Math.Abs(z - chunkZ) <= reach)
                    return true;
            }
        }

        return false;
    }
}

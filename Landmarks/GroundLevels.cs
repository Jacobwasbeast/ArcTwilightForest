using System;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;

namespace ArcTwilightForest.Landmarks;

internal sealed class GroundLevels
{
    private const int Width = 16;
    private const int SlotCount = 16;

    private readonly TwilightBiomeSource _biomes;
    private readonly TerrainHeights _terrain;
    private readonly double[][] _heights = new double[SlotCount][];
    private readonly long[] _chunks = new long[SlotCount];

    internal GroundLevels(long seed, TwilightBiomeSource biomes)
    {
        _biomes = biomes;
        _terrain = new TerrainHeights(seed, biomes);
    }

    internal ForestBiome GetKind(int x, int z) => _biomes.GetKind(x, z);

    internal int GetTop(int x, int z) => Math.Max(GetFloor(x, z), TerrainHeights.SeaLevel - 1);

    internal int GetFloor(int x, int z)
    {
        int chunkX = x >> 4;
        int chunkZ = z >> 4;
        long chunk = ChunkPos.AsLong(chunkX, chunkZ);
        int slot = (chunkX & 3) << 2 | chunkZ & 3;
        if (_heights[slot] == null || _chunks[slot] != chunk)
        {
            _heights[slot] ??= new double[Width * Width];
            _terrain.Fill(chunkX, chunkZ, _heights[slot]);
            _chunks[slot] = chunk;
        }

        return (int)Math.Ceiling(_heights[slot][(z & 15) * Width + (x & 15)]) - 1;
    }

    internal int GetAverage(int x0, int z0, int x1, int z1, int lines)
    {
        var tops = new int[lines * lines];
        for (int i = 0; i < tops.Length; ++i)
            tops[i] = GetTop(Step(x0, x1, i % lines, lines - 1), Step(z0, z1, i / lines, lines - 1));
        Array.Sort(tops);
        double sum = 0.0;
        double weights = 0.0;
        for (int i = 0; i < tops.Length; ++i)
        {
            double weight = tops.Length - i;
            sum += weight * tops[i];
            weights += weight;
        }

        return (int)Math.Floor(sum / weights + 0.5);
    }

    private static int Step(int from, int to, int step, int steps) =>
        step == 0 ? from : from + (to - from - 1) * step / steps + 1;
}

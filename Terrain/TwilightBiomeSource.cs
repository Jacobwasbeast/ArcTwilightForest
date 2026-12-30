using System;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Layers;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain;

internal sealed class TwilightBiomeSource : BiomeSource
{
    private readonly object _gate = new();
    private readonly BiomeLayer _layout;

    internal TwilightBiomeSource(long seed) => _layout = BiomeLayout.Create(seed);

    internal ForestBiome GetKind(int blockX, int blockZ)
    {
        lock (_gate)
            return _layout.Get(blockX >> 2, blockZ >> 2);
    }

    internal void FillCells(int cellX, int cellZ, int width, ForestBiome[] cells)
    {
        lock (_gate)
        {
            for (int i = 0; i < width * width; ++i)
                cells[i] = _layout.Get(cellX + i % width, cellZ + i / width);
        }
    }

    public override Biome GetBiome(BlockPos pos) => TwilightBiomes.Get(GetKind(pos.X, pos.Z));

    public override Biome GetBiome(BlockPos pos, Biome fallback) => GetBiome(pos);

    public override void GetRawBiomeBlock(ref Biome[] biomes, int x, int z, int width, int height)
    {
        Array.Resize(ref biomes, width * height);
        lock (_gate)
        {
            for (int i = 0; i < biomes.Length; ++i)
                biomes[i] = TwilightBiomes.Get(_layout.Get(x + i % width, z + i / width));
        }
    }

    public override void GetRawBiomeIndices(ref int[] biomeIndices, int x, int z, int width, int height)
    {
        Array.Resize(ref biomeIndices, width * height);
        lock (_gate)
        {
            for (int i = 0; i < biomeIndices.Length; ++i)
                biomeIndices[i] = TwilightBiomes.Get(_layout.Get(x + i % width, z + i / width)).Id;
        }
    }

    public override void GetBiomeBlock(ref Biome[] biomes, int x, int z, int width, int height, bool useCache)
    {
        Array.Resize(ref biomes, width * height);
        lock (_gate)
        {
            for (int i = 0; i < biomes.Length; ++i)
                biomes[i] = TwilightBiomes.Get(_layout.Get(x + i % width >> 2, z + i / width >> 2));
        }
    }

    public override byte[] GetBiomeIndexBlock(int x, int z, int width, int height)
    {
        byte[] indices = null;
        GetBiomeIndexBlock(ref indices, x, z, width, height, false);
        return indices;
    }

    public override void GetBiomeIndexBlock(ref byte[] biomeIndices, int x, int z, int width, int height,
        bool useCache)
    {
        Array.Resize(ref biomeIndices, width * height);
        lock (_gate)
        {
            for (int i = 0; i < biomeIndices.Length; ++i)
                biomeIndices[i] = (byte)TwilightBiomes.Get(_layout.Get(x + i % width >> 2, z + i / width >> 2)).Id;
        }
    }

    public override bool ContainsOnly(int x, int z, int radius, List<Biome> biomes)
    {
        for (int cellZ = z - radius >> 2; cellZ <= z + radius >> 2; ++cellZ)
        {
            for (int cellX = x - radius >> 2; cellX <= x + radius >> 2; ++cellX)
            {
                if (!biomes.Contains(TwilightBiomes.Get(GetKind(cellX << 2, cellZ << 2))))
                    return false;
            }
        }

        return true;
    }

    public override BlockPos? FindBiome(int x, int z, int radius, List<Biome> biomes, Random random)
    {
        BlockPos? result = null;
        int found = 0;
        for (int cellZ = z - radius >> 2; cellZ <= z + radius >> 2; ++cellZ)
        {
            for (int cellX = x - radius >> 2; cellX <= x + radius >> 2; ++cellX)
            {
                if (!biomes.Contains(TwilightBiomes.Get(GetKind(cellX << 2, cellZ << 2))))
                    continue;
                if (result == null || random.NextInt(found + 1) == 0)
                    result = new BlockPos(cellX << 2, 0, cellZ << 2);
                ++found;
            }
        }

        return result;
    }

    public override bool IsFixedBiome() => false;

    public override Biome GetFixedBiome() => null;
}

using System;

namespace ArcTwilightForest.Terrain.Layers;

internal abstract class BiomeLayer
{
    private const int CacheSize = 1024;
    private const int RowStride = 37;
    private const long Unused = long.MinValue;

    private readonly long[] _keys = new long[CacheSize];
    private readonly ForestBiome[] _biomes = new ForestBiome[CacheSize];

    protected BiomeLayer(long worldSeed, long salt)
    {
        Seed = LayerRandom.MixSeed(worldSeed, salt);
        Array.Fill(_keys, Unused);
    }

    protected long Seed { get; }

    internal ForestBiome Get(int x, int z)
    {
        long key = (long)x << 32 | (uint)z;
        int slot = x + z * RowStride & CacheSize - 1;
        if (_keys[slot] == key)
            return _biomes[slot];
        ForestBiome biome = Compute(x, z);
        _keys[slot] = key;
        _biomes[slot] = biome;
        return biome;
    }

    protected abstract ForestBiome Compute(int x, int z);
}

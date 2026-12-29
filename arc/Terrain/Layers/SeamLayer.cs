using System;

namespace ArcTwilightForest.Terrain.Layers;

internal sealed class SeamLayer : BiomeLayer
{
    private readonly ForestBiome _seam;
    private readonly ForestBiome[] _openBiomes;
    private readonly (ForestBiome First, ForestBiome Second)[] _openPairs;
    private readonly BiomeLayer _parent;

    internal SeamLayer(long worldSeed, long salt, ForestBiome seam, ForestBiome[] openBiomes,
        (ForestBiome First, ForestBiome Second)[] openPairs, BiomeLayer parent) : base(worldSeed, salt)
    {
        _seam = seam;
        _openBiomes = openBiomes;
        _openPairs = openPairs;
        _parent = parent;
    }

    protected override ForestBiome Compute(int x, int z)
    {
        ForestBiome center = _parent.Get(x, z);
        return IsDivided(center, _parent.Get(x + 1, z)) || IsDivided(center, _parent.Get(x - 1, z))
                                                        || IsDivided(center, _parent.Get(x, z + 1))
                                                        || IsDivided(center, _parent.Get(x, z - 1))
            ? _seam
            : center;
    }

    private bool IsDivided(ForestBiome first, ForestBiome second)
    {
        if (first == second || Array.IndexOf(_openBiomes, first) >= 0 || Array.IndexOf(_openBiomes, second) >= 0)
            return false;
        foreach ((ForestBiome left, ForestBiome right) in _openPairs)
        {
            if (first == left && second == right || first == right && second == left)
                return false;
        }

        return true;
    }
}

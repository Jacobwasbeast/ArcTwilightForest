namespace ArcTwilightForest.Terrain.Layers;

internal sealed class CompanionLayer : BiomeLayer
{
    private readonly (ForestBiome Key, ForestBiome Companion)[] _pairs;
    private readonly BiomeLayer _parent;

    internal CompanionLayer(long worldSeed, long salt, (ForestBiome Key, ForestBiome Companion)[] pairs,
        BiomeLayer parent) : base(worldSeed, salt)
    {
        _pairs = pairs;
        _parent = parent;
    }

    protected override ForestBiome Compute(int x, int z)
    {
        ForestBiome center = _parent.Get(x, z);
        ForestBiome north = _parent.Get(x, z - 1);
        ForestBiome south = _parent.Get(x, z + 1);
        ForestBiome west = _parent.Get(x - 1, z);
        ForestBiome east = _parent.Get(x + 1, z);
        foreach ((ForestBiome key, ForestBiome companion) in _pairs)
        {
            if (center != key && (north == key || south == key || west == key || east == key))
                return companion;
        }

        return center;
    }
}

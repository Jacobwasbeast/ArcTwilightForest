namespace ArcTwilightForest.Terrain.Layers;

internal sealed class BorderLayer : BiomeLayer
{
    private readonly ForestBiome _target;
    private readonly ForestBiome _border;
    private readonly BiomeLayer _parent;

    internal BorderLayer(long worldSeed, long salt, ForestBiome target, ForestBiome border, BiomeLayer parent)
        : base(worldSeed, salt)
    {
        _target = target;
        _border = border;
        _parent = parent;
    }

    protected override ForestBiome Compute(int x, int z)
    {
        ForestBiome center = _parent.Get(x, z);
        if (center == _target)
            return center;
        for (int beside = 0; beside < 9; ++beside)
        {
            if (_parent.Get(x + beside % 3 - 1, z + beside / 3 - 1) == _target)
                return _border;
        }

        return center;
    }
}

namespace ArcTwilightForest.Terrain.Layers;

internal sealed class SmoothLayer : BiomeLayer
{
    private readonly BiomeLayer _parent;

    internal SmoothLayer(long worldSeed, long salt, BiomeLayer parent) : base(worldSeed, salt) => _parent = parent;

    protected override ForestBiome Compute(int x, int z)
    {
        ForestBiome north = _parent.Get(x, z - 1);
        ForestBiome west = _parent.Get(x - 1, z);
        bool isRowEven = west == _parent.Get(x + 1, z);
        bool isColumnEven = north == _parent.Get(x, z + 1);
        if (isRowEven != isColumnEven)
            return isRowEven ? west : north;
        return isRowEven ? new LayerRandom(Seed, x, z).Pick(west, north) : _parent.Get(x, z);
    }
}

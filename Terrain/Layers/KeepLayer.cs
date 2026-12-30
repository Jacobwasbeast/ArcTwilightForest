namespace ArcTwilightForest.Terrain.Layers;

internal sealed class KeepLayer : BiomeLayer
{
    private readonly ForestBiome _kept;
    private readonly BiomeLayer _filtered;
    private readonly BiomeLayer _fallback;

    internal KeepLayer(long worldSeed, long salt, ForestBiome kept, BiomeLayer filtered, BiomeLayer fallback)
        : base(worldSeed, salt)
    {
        _kept = kept;
        _filtered = filtered;
        _fallback = fallback;
    }

    protected override ForestBiome Compute(int x, int z)
    {
        return _filtered.Get(x, z) == _kept ? _kept : _fallback.Get(x, z);
    }
}

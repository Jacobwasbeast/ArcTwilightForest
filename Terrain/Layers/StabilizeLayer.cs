namespace ArcTwilightForest.Terrain.Layers;

internal sealed class StabilizeLayer : BiomeLayer
{
    private const int Grid = 4;

    private readonly BiomeLayer _parent;

    internal StabilizeLayer(long worldSeed, long salt, BiomeLayer parent) : base(worldSeed, salt) => _parent = parent;

    protected override ForestBiome Compute(int x, int z)
    {
        int centerX = x + 1 & -Grid;
        int centerZ = z + 1 & -Grid;
        return x <= centerX + 1 && z <= centerZ + 1 ? _parent.Get(centerX, centerZ) : _parent.Get(x, z);
    }
}

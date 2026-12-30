using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Terrain.Layers;

internal sealed class KeyBiomesLayer : BiomeLayer
{
    private const long ColumnSalt = 25117L;
    private const long RowSalt = 151121L;
    private const int Quarter = 4;
    private const int Group = Quarter * 2;

    private readonly long _worldSeed;
    private readonly ForestBiome[] _keys;
    private readonly BiomeLayer _parent;

    internal KeyBiomesLayer(long worldSeed, long salt, ForestBiome[] keys, BiomeLayer parent) : base(worldSeed, salt)
    {
        _worldSeed = worldSeed;
        _keys = keys;
        _parent = parent;
    }

    protected override ForestBiome Compute(int x, int z)
    {
        var random = new Random(_worldSeed + (x & -Quarter) * ColumnSalt + (z & -Quarter) * RowSalt);
        int keyX = random.NextInt(2) + 1;
        int keyZ = random.NextInt(2) + 1;
        if ((x & Quarter - 1) != keyX || (z & Quarter - 1) != keyZ)
            return _parent.Get(x, z);
        random.SetSeed(_worldSeed + x / Group * ColumnSalt + z / Group * RowSalt);
        int turn = random.NextInt(3) + ((x & Quarter) == 0 ? 0 : 2) + ((z & Quarter) == 0 ? 0 : 1);
        return _keys[turn % _keys.Length];
    }
}

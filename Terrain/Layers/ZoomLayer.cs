namespace ArcTwilightForest.Terrain.Layers;

internal sealed class ZoomLayer : BiomeLayer
{
    private readonly BiomeLayer _parent;

    internal ZoomLayer(long worldSeed, long salt, BiomeLayer parent) : base(worldSeed, salt) => _parent = parent;

    protected override ForestBiome Compute(int x, int z)
    {
        int parentX = x >> 1;
        int parentZ = z >> 1;
        ForestBiome corner = _parent.Get(parentX, parentZ);
        bool isBetweenColumns = (x & 1) != 0;
        bool isBetweenRows = (z & 1) != 0;
        if (!isBetweenColumns && !isBetweenRows)
            return corner;
        var random = new LayerRandom(Seed, parentX << 1, parentZ << 1);
        ForestBiome south = _parent.Get(parentX, parentZ + 1);
        ForestBiome alongRow = random.Pick(corner, south);
        if (!isBetweenColumns)
            return alongRow;
        ForestBiome east = _parent.Get(parentX + 1, parentZ);
        ForestBiome alongColumn = random.Pick(corner, east);
        return isBetweenRows
            ? PickMostCommon(random, corner, east, south, _parent.Get(parentX + 1, parentZ + 1))
            : alongColumn;
    }

    private static ForestBiome PickMostCommon(LayerRandom random, ForestBiome first, ForestBiome second,
        ForestBiome third, ForestBiome fourth)
    {
        if (second == third && third == fourth)
            return second;
        if (first == second && (first == third || first == fourth || third != fourth))
            return first;
        if (first == third && (first == fourth || second != fourth))
            return first;
        if (first == fourth && second != third)
            return first;
        if (second == third && first != fourth || second == fourth && first != third)
            return second;
        return third == fourth && first != second ? third : random.Pick(first, second, third, fourth);
    }
}

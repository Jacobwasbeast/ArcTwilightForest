namespace ArcTwilightForest.Terrain.Layers;

internal struct LayerRandom
{
    private const long Multiplier = 6364136223846793005L;
    private const long Increment = 1442695040888963407L;
    private const int DiscardedBits = 24;

    private readonly long _seed;
    private long _state;

    internal LayerRandom(long seed, int x, int z)
    {
        _seed = seed;
        _state = Step(Step(Step(Step(seed, x), z), x), z);
    }

    internal static long MixSeed(long worldSeed, long salt)
    {
        long mixed = Step(Step(Step(salt, salt), salt), salt);
        return Step(Step(Step(worldSeed, mixed), mixed), mixed);
    }

    internal int Next(int limit)
    {
        long result = (_state >> DiscardedBits) % limit;
        _state = Step(_state, _seed);
        return (int)(result < 0 ? result + limit : result);
    }

    internal ForestBiome Pick(ForestBiome first, ForestBiome second) => Next(2) == 0 ? first : second;

    internal ForestBiome Pick(ForestBiome first, ForestBiome second, ForestBiome third, ForestBiome fourth)
    {
        return Next(4) switch
        {
            0 => first,
            1 => second,
            2 => third,
            _ => fourth
        };
    }

    private static long Step(long state, long salt)
    {
        return unchecked(state * (state * Multiplier + Increment) + salt);
    }
}

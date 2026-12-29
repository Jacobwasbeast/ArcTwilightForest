namespace ArcTwilightForest.Terrain.Layers;

internal sealed class RandomBiomeLayer : BiomeLayer
{
    private readonly int _rarity;
    private readonly ForestBiome[] _common;
    private readonly ForestBiome[] _rare;

    internal RandomBiomeLayer(long worldSeed, long salt, int rarity, ForestBiome[] common, ForestBiome[] rare)
        : base(worldSeed, salt)
    {
        _rarity = rarity;
        _common = common;
        _rare = rare;
    }

    protected override ForestBiome Compute(int x, int z)
    {
        var random = new LayerRandom(Seed, x, z);
        ForestBiome[] choices = random.Next(_rarity) == 0 ? _rare : _common;
        return choices[random.Next(choices.Length)];
    }
}

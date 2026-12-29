namespace ArcTwilightForest.Terrain.Layers;

internal static class BiomeLayout
{
    private const int RareBiomeRarity = 15;
    private const long FirstZoomSalt = 1000L;

    private static readonly ForestBiome[] s_common =
    {
        ForestBiome.Forest, ForestBiome.DenseForest, ForestBiome.MushroomForest, ForestBiome.OakSavannah,
        ForestBiome.FireflyForest
    };
    private static readonly ForestBiome[] s_rare =
    {
        ForestBiome.Lake, ForestBiome.DenseMushroomForest, ForestBiome.EnchantedForest, ForestBiome.Clearing,
        ForestBiome.SpookyForest
    };
    private static readonly ForestBiome[] s_keys =
    {
        ForestBiome.Glacier, ForestBiome.FireSwamp, ForestBiome.DarkForestCenter, ForestBiome.FinalPlateau
    };
    private static readonly (ForestBiome Key, ForestBiome Companion)[] s_companions =
    {
        (ForestBiome.FireSwamp, ForestBiome.Swamp), (ForestBiome.Glacier, ForestBiome.SnowyForest),
        (ForestBiome.DarkForestCenter, ForestBiome.DarkForest), (ForestBiome.FinalPlateau, ForestBiome.Highlands)
    };
    private static readonly ForestBiome[] s_streamless =
    {
        ForestBiome.Lake, ForestBiome.Thornlands, ForestBiome.Clearing, ForestBiome.OakSavannah
    };
    private static readonly (ForestBiome First, ForestBiome Second)[] s_joined =
    {
        (ForestBiome.SnowyForest, ForestBiome.Glacier),
        (ForestBiome.MushroomForest, ForestBiome.DenseMushroomForest), (ForestBiome.Swamp, ForestBiome.FireSwamp),
        (ForestBiome.DarkForest, ForestBiome.DarkForestCenter), (ForestBiome.Highlands, ForestBiome.FinalPlateau)
    };

    internal static BiomeLayer Create(long seed)
    {
        BiomeLayer forests = new RandomBiomeLayer(seed, 1L, RareBiomeRarity, s_common, s_rare);
        forests = new KeyBiomesLayer(seed, 1000L, s_keys, forests);
        forests = new CompanionLayer(seed, 1000L, s_companions, forests);
        forests = new ZoomLayer(seed, FirstZoomSalt, forests);
        forests = new ZoomLayer(seed, FirstZoomSalt + 1L, forests);
        forests = new StabilizeLayer(seed, 700L, forests);
        forests = new BorderLayer(seed, 500L, ForestBiome.FinalPlateau, ForestBiome.Thornlands, forests);
        for (long zoom = 2L; zoom < 6L; ++zoom)
            forests = new ZoomLayer(seed, FirstZoomSalt + zoom, forests);
        var streams = new SmoothLayer(seed, 7000L,
            new SeamLayer(seed, 1L, ForestBiome.Stream, s_streamless, s_joined, forests));
        return new KeepLayer(seed, 100L, ForestBiome.Stream, streams, forests);
    }
}

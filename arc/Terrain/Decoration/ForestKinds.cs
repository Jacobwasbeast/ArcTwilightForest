namespace ArcTwilightForest.Terrain.Decoration;

internal static class ForestKinds
{
    internal const uint Clearing = 1u << (int)ForestBiome.Clearing;
    internal const uint DenseForest = 1u << (int)ForestBiome.DenseForest;
    internal const uint DenseMushrooms = 1u << (int)ForestBiome.DenseMushroomForest;
    internal const uint Enchanted = 1u << (int)ForestBiome.EnchantedForest;
    internal const uint FinalPlateau = 1u << (int)ForestBiome.FinalPlateau;
    internal const uint FireSwamp = 1u << (int)ForestBiome.FireSwamp;
    internal const uint Fireflies = 1u << (int)ForestBiome.FireflyForest;
    internal const uint Forest = 1u << (int)ForestBiome.Forest;
    internal const uint Highlands = 1u << (int)ForestBiome.Highlands;
    internal const uint Lake = 1u << (int)ForestBiome.Lake;
    internal const uint Mushrooms = 1u << (int)ForestBiome.MushroomForest;
    internal const uint Savannah = 1u << (int)ForestBiome.OakSavannah;
    internal const uint Snowy = 1u << (int)ForestBiome.SnowyForest;
    internal const uint Spooky = 1u << (int)ForestBiome.SpookyForest;
    internal const uint Stream = 1u << (int)ForestBiome.Stream;
    internal const uint Swamp = 1u << (int)ForestBiome.Swamp;
    internal const uint Thornlands = 1u << (int)ForestBiome.Thornlands;
    internal const uint Dark = 1u << (int)ForestBiome.DarkForest | 1u << (int)ForestBiome.DarkForestCenter;
    internal const uint Everywhere = uint.MaxValue;
    internal const uint MushroomWoods = Mushrooms | DenseMushrooms;
    internal const uint LeafyWoods = Forest | DenseForest | Fireflies | MushroomWoods;
    internal const uint CampSites = Forest | Fireflies | Mushrooms | Clearing | Savannah;
    internal const uint OpenWoods = LeafyWoods | Clearing | Savannah;
    internal const uint HollowTrees = LeafyWoods | Savannah | Enchanted | FireSwamp;
    internal const uint Grassy = OpenWoods | Swamp | FireSwamp | Spooky;
    internal const uint Homesteads = OpenWoods | Enchanted | Highlands | Swamp;
    internal const uint WithRuins = OpenWoods | Enchanted | Swamp | FireSwamp | Highlands | Thornlands;
    internal const uint Rooted = Everywhere & ~(FinalPlateau | Highlands | Thornlands);
}

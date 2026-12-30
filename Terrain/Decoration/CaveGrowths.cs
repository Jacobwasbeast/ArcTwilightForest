using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Bushes;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.Mushrooms;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class CaveGrowths
{
    private const int LowestBerries = TerrainHeights.SeaLevel - 10;
    private const int HighestBerries = TerrainHeights.SeaLevel - 8;
    private const int CommonBerries = 3;
    private const int EnchantedBerries = 5;

    internal static void Add(List<ForestGrowth> growths)
    {
        growths.Add(new ForestGrowth(ForestKinds.Rooted, new ForestPlacement
        {
            Feature = new UndergroundPlantFeature(Find("root_strand"), int.MaxValue), Spot = ForestSpot.Top, Count = 4,
            Use = LandUse.Underground
        }));
        growths.Add(new ForestGrowth(ForestKinds.Rooted, new ForestPlacement
        {
            Feature = new UndergroundPlantFeature(Find("torchberry_plant"), int.MaxValue), Spot = ForestSpot.Depth,
            Count = 8, Highest = TerrainHeights.SeaLevel + 60, Use = LandUse.Underground
        }));
        const uint common = ForestKinds.OpenWoods | ForestKinds.Lake | ForestKinds.Stream;
        AddBerries(growths, common, "iron", CommonBerries);
        AddBerries(growths, common, "gold", CommonBerries);
        AddBerries(growths, common, "copper", CommonBerries);
        AddBerries(growths, ForestKinds.Enchanted, "iron", EnchantedBerries);
        AddBerries(growths, ForestKinds.Enchanted, "gold", EnchantedBerries);
        AddBerries(growths, ForestKinds.Enchanted, "copper", EnchantedBerries);
        AddBerries(growths, ForestKinds.Enchanted, "essence", EnchantedBerries);
        growths.Add(new ForestGrowth(ForestKinds.Highlands, new ForestPlacement
        {
            Feature = new UndergroundPlantFeature(Find("trollvidr"), int.MaxValue) { Rare = Find("unripe_trollber") },
            Spot = ForestSpot.Layers, Count = 12
        }));
        BlockState mushgloom = TwilightMushrooms.Mushgloom.DefaultBlockState;
        growths.Add(new ForestGrowth(ForestKinds.Highlands, new ForestPlacement
        {
            Feature = new UndergroundPlantFeature(mushgloom, int.MaxValue), Spot = ForestSpot.Depth, Repeats = 3,
            StartsAtCorner = true, Highest = TerrainHeights.SeaLevel + 15, Use = LandUse.Underground
        }));
    }

    private static void AddBerries(List<ForestGrowth> growths, uint kinds, string metal, int rarity)
    {
        growths.Add(new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = new UndergroundPlantFeature(
                Find(metal + "_oreberry").SetValue(BushBlock.Age, BushBlock.RipeAge), 1),
            Spot = ForestSpot.Depth, Rarity = rarity, Lowest = LowestBerries, Highest = HighestBerries,
            Use = LandUse.Underground
        }));
    }

    private static BlockState Find(string name) => TwilightRegistry.FindBlock(name).DefaultBlockState;
}

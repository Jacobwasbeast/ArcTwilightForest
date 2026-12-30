using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class BushGrowths
{
    internal static void Add(List<ForestGrowth> growths)
    {
        const uint blueberries = ForestKinds.Clearing | ForestKinds.DenseForest | ForestKinds.Forest |
                                 ForestKinds.Mushrooms | ForestKinds.Highlands;
        AddBush(growths, ForestKinds.Clearing | ForestKinds.DenseForest | ForestKinds.Mushrooms, "raspberry", 50);
        AddBush(growths, ForestKinds.Swamp, "raspberry", 200);
        AddBush(growths, blueberries, "blueberry", 50);
        AddBush(growths, ForestKinds.Snowy, "blueberry", 100);
        AddBush(growths, ForestKinds.LeafyWoods & ~ForestKinds.Forest, "blackberry", 200);
        AddBush(growths, ForestKinds.Swamp, "blackberry", 25);
        AddBush(growths, ForestKinds.Snowy, "maloberry", 25);
    }

    private static void AddBush(List<ForestGrowth> growths, uint kinds, string berry, int rarity)
    {
        growths.Add(new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = new BerryBushFeature(TwilightRegistry.FindBlock(berry + "_bush")), Spot = ForestSpot.Top,
            Rarity = rarity, Use = LandUse.Surface
        }));
    }
}

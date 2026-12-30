using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ConsolesForever.Levels.Generation.Features;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class SnowGrowths
{
    internal static void Add(List<ForestGrowth> growths)
    {
        growths.Add(Make(ForestKinds.Snowy, new SnowUnderTreesFeature()));
        growths.Add(Make(ForestKinds.Everywhere, new FreezeFeature()));
        growths.Add(Make(ForestKinds.Enchanted, new EnchantedVineFeature()));
    }

    private static ForestGrowth Make(uint kinds, Feature feature)
    {
        return new ForestGrowth(kinds, new ForestPlacement { Feature = feature, StartsAtCorner = true });
    }
}

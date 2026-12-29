using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class LakeGrowths
{
    internal static void Add(List<ForestGrowth> growths)
    {
        var water = new SmallLakeFeature(GameBlocks.Water.DefaultBlockState, null, null);
        var ice = new SmallLakeFeature(GameBlocks.Water.DefaultBlockState, GameBlocks.Ice.DefaultBlockState, null);
        var lava = new SmallLakeFeature(GameBlocks.Lava.DefaultBlockState, null, GameBlocks.Stone.DefaultBlockState);
        growths.Add(Make(ForestKinds.OpenWoods, water, 32));
        growths.Add(Make(ForestKinds.Enchanted, water, 4));
        growths.Add(Make(ForestKinds.FireSwamp, lava, 10));
        growths.Add(Make(ForestKinds.Snowy, ice, 4));
    }

    private static ForestGrowth Make(uint kinds, SmallLakeFeature lake, int rarity)
    {
        return new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = lake, Spot = ForestSpot.Floor, Rarity = rarity, Use = LandUse.Surface | LandUse.Underground
        });
    }
}

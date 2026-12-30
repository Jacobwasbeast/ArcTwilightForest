using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.Jars;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class SpookyGrowths
{
    internal static void Add(List<ForestGrowth> growths)
    {
        var jars = new RandomFeature(new LamppostFeature(TwilightJars.FireflyJar.DefaultBlockState),
            new FeatureChoice(0.1f, new LamppostFeature(TwilightJars.CicadaJar.DefaultBlockState)));
        growths.Add(new ForestGrowth(ForestKinds.Fireflies, new ForestPlacement
        {
            Feature = jars, Spot = ForestSpot.Floor, Rarity = 2, Use = LandUse.Surface | LandUse.Underground
        }));
        growths.Add(new ForestGrowth(ForestKinds.Spooky, new ForestPlacement
        {
            Feature = new LamppostFeature(GameBlocks.JackOLantern.DefaultBlockState), Spot = ForestSpot.Floor,
            Rarity = 10, Use = LandUse.Surface
        }));
        growths.Add(new ForestGrowth(ForestKinds.Spooky,
            new ForestPlacement { Feature = new CobwebFeature(), Count = 60 }));
        growths.Add(new ForestGrowth(ForestKinds.Spooky,
            new ForestPlacement { Feature = new LeafPileFeature(), Spot = ForestSpot.Top, Use = LandUse.Surface }));
    }
}

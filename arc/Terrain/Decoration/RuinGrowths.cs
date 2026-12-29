using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.HollowLogs;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class RuinGrowths
{
    private const int LogRarity = 40;

    internal static void Add(List<ForestGrowth> growths)
    {
        TreePalette oak = TreePalette.Of(TwilightWoods.TwilightOak, TwilightTrees.OakLeaves);
        growths.Add(Make(ForestKinds.WithRuins, new StoneSpikeFeature(), 77));
        growths.Add(Make(ForestKinds.WithRuins, new MonolithFeature(), 90));
        growths.Add(Make(ForestKinds.WithRuins, new HollowStumpFeature(oak), 80));
        growths.Add(Make(ForestKinds.WithRuins, new GreatLogFeature(), 85));
        Feature twilightOak = MakeLog(TwilightWoods.TwilightOak.Log, "twilight_oak_log");
        Feature canopy = MakeLog(TwilightWoods.Canopy.Log, "canopy_log");
        Feature spruce = MakeLog(GameBlocks.SpruceLog, "spruce_log");
        var mixed = new RandomFeature(twilightOak,
            new FeatureChoice(0.1f, MakeLog(GameBlocks.BirchLog, "birch_log")),
            new FeatureChoice(0.2f, MakeLog(GameBlocks.OakLog, "oak_log")), new FeatureChoice(0.4f, canopy));
        growths.Add(Make(ForestKinds.OpenWoods | ForestKinds.Enchanted, mixed, LogRarity,
            LandUse.Surface | LandUse.Underground));
        growths.Add(Make(ForestKinds.Highlands | ForestKinds.Snowy, spruce, LogRarity));
        growths.Add(Make(ForestKinds.Spooky, twilightOak, LogRarity));
        growths.Add(Make(ForestKinds.Spooky, canopy, LogRarity));
        growths.Add(Make(ForestKinds.Swamp, MakeLog(TwilightWoods.Mangrove.Log, "mangrove_log"), LogRarity));
    }

    private static Feature MakeLog(Block log, string name)
    {
        var hollow = (LyingHollowLogBlock)TwilightRegistry.FindBlock("hollow_" + name + "_horizontal");
        return new FallenLogFeature(log, hollow);
    }

    private static ForestGrowth Make(uint kinds, Feature feature, int rarity,
        LandUse use = LandUse.Surface)
    {
        return new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = feature, Spot = ForestSpot.Floor, Rarity = rarity, Use = use
        });
    }
}

using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.Terrain.Ruins;
using ArcTwilightForest.Landmarks.Templates;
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
    private const int HutMargin = 16;

    internal static void Add(List<ForestGrowth> growths)
    {
        TreePalette oak = TreePalette.Of(TwilightWoods.TwilightOak, TwilightTrees.OakLeaves);
        AddBuildings(growths);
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

    private static void AddBuildings(List<ForestGrowth> growths)
    {
        const LandUse deep = LandUse.Surface | LandUse.Underground;
        growths.Add(Make(ForestKinds.Homesteads, new DruidHut(), 105, deep, HutMargin));
        growths.Add(Make(ForestKinds.Homesteads,
            new RandomFeature(new SimpleWell(), new FeatureChoice(0.05f, new FancyWell())), 80, deep));
        growths.Add(Make(ForestKinds.Homesteads, new FoundationFeature(), 90));
        growths.Add(Make(ForestKinds.Homesteads,
            new StoneRuin(AgedMasonry.StoneBricks, "ruins/grove_pillar", "ruins/grove_arch"), 110));
        growths.Add(Make(ForestKinds.WithRuins, new StoneRuin(AgedMasonry.Cobblestone, "ruins/stone_circle"), 105));
        growths.Add(Make(ForestKinds.Spooky, new Graveyard(), 70));
    }

    private static Feature MakeLog(Block log, string name)
    {
        var hollow = (LyingHollowLogBlock)TwilightRegistry.FindBlock("hollow_" + name + "_horizontal");
        return new FallenLogFeature(log, hollow);
    }

    private static ForestGrowth Make(uint kinds, Feature feature, int rarity,
        LandUse use = LandUse.Surface, int margin = 0)
    {
        return new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = feature, Spot = ForestSpot.Floor, Rarity = rarity, Use = use, Margin = margin
        });
    }
}

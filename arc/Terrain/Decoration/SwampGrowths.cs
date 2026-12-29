using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.Jets;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Woods;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class SwampGrowths
{
    private const int DeepestMangrove = 6;
    private const int ReedTries = 20;
    private const int ReedSpread = 4;

    internal static void Add(List<ForestGrowth> growths)
    {
        TreePalette mangrove = TreePalette.Of(TwilightWoods.Mangrove, TwilightTrees.MangroveLeaves);
        growths.Add(new ForestGrowth(ForestKinds.Swamp, new ForestPlacement
        {
            Feature = TreeRecipes.MakeMangrove(mangrove, false), Spot = ForestSpot.Top, Count = 3, Extra = 1,
            DeepestWater = DeepestMangrove
        }));
        var reeds = new PlantPatchFeature(GameBlocks.SugarCane.DefaultBlockState)
        {
            Tries = ReedTries, Spread = ReedSpread, Rise = 0, NeedsWater = true
        };
        growths.Add(Make(ForestKinds.Grassy | ForestKinds.Enchanted, reeds, 6));
        growths.Add(Make(ForestKinds.Swamp | ForestKinds.FireSwamp, reeds, 3));
        growths.Add(Make(ForestKinds.Swamp | ForestKinds.Spooky,
            new PlantPatchFeature(GameBlocks.DeadBush.DefaultBlockState) { Tries = 4 }, 1));
        AddWaterPlants(growths);
        growths.Add(Make(ForestKinds.FireSwamp, new JetPoolFeature(TwilightJets.FireJet), 1));
        growths.Add(Make(ForestKinds.FireSwamp, new JetPoolFeature(TwilightJets.Smoker), 1));
        growths.Add(new ForestGrowth(ForestKinds.Thornlands, new ForestPlacement
        {
            Feature = new ThornFeature(), Spot = ForestSpot.Floor, Chance = 0.7f, CoversChunk = true
        }));
    }

    private static void AddWaterPlants(List<ForestGrowth> growths)
    {
        growths.Add(new ForestGrowth(ForestKinds.Swamp, new ForestPlacement
        {
            Feature = new HugeLilyPadFeature(), Spot = ForestSpot.Top, Rarity = 20, Repeats = 10
        }));
        growths.Add(new ForestGrowth(ForestKinds.Swamp, new ForestPlacement
        {
            Feature = new HugeWaterLilyFeature(), Spot = ForestSpot.Top, Rarity = 25, Repeats = 5
        }));
        growths.Add(new ForestGrowth(ForestKinds.Swamp, new ForestPlacement
        {
            Feature = new WaterlilyFeature(), Spot = ForestSpot.Top, Count = 4
        }));
        growths.Add(new ForestGrowth(ForestKinds.Lake | ForestKinds.Stream, new ForestPlacement
        {
            Feature = new SeagrassFeature(), Spot = ForestSpot.Top, Count = 6
        }));
    }

    private static ForestGrowth Make(uint kinds, Feature feature, int rarity)
    {
        return new ForestGrowth(kinds, new ForestPlacement { Feature = feature, Rarity = rarity });
    }
}

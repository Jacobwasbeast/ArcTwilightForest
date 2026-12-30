using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Trees.Features;
using ArcTwilightForest.Woods;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Levels.Generation.Features.Trees;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class TreeGrowths
{
    private const float BushChance = 1.0f / 3.0f;

    internal static void Add(List<ForestGrowth> growths)
    {
        AddWoods(growths);
        AddDarkWoods(growths);
        AddEnchantedWoods(growths);
        AddColdWoods(growths);
    }

    private static void AddWoods(List<ForestGrowth> growths)
    {
        TreePalette oakWood = TreePalette.Of(TwilightWoods.TwilightOak, TwilightTrees.OakLeaves);
        TreePalette canopyWood = TreePalette.Of(TwilightWoods.Canopy, TwilightTrees.CanopyLeaves);
        var oak = new OakFeature(oakWood, new TreeClearance(1, 0, 1), false);
        var largeOak = new LargeOakFeature(oakWood, false);
        Feature canopy = TreeRecipes.MakeCanopy(canopyWood, false);
        var mixed = new RandomFeature(oak, new FeatureChoice(0.25f, new BirchFeature(false, false)),
            new FeatureChoice(0.25f, new TreeFeature(false)));
        var tall = new RandomFeature(oak, new FeatureChoice(0.6f, canopy));
        var dense = new RandomFeature(oak, new FeatureChoice(0.7f, canopy));
        var glowing = new RandomFeature(oak, new FeatureChoice(0.33f, canopy),
            new FeatureChoice(0.45f, TreeRecipes.MakeFireflyCanopy(canopyWood)));
        var swampy = new OakFeature(oakWood, new TreeClearance(1, 0, 1), false) { VineChance = 0.125f };
        const uint oaks = ForestKinds.LeafyWoods & ~ForestKinds.DenseForest | ForestKinds.Savannah |
                          ForestKinds.Spooky;
        growths.Add(Make(ForestKinds.Enchanted | ForestKinds.DenseForest, dense, 5));
        growths.Add(Make(ForestKinds.Fireflies, glowing, 3));
        growths.Add(new ForestGrowth(ForestKinds.LeafyWoods, Plant(mixed, 1, 0)));
        growths.Add(Make(oaks, oak, 1));
        growths.Add(Make(oaks, largeOak, 1));
        growths.Add(Make(ForestKinds.Forest | ForestKinds.MushroomWoods | ForestKinds.Enchanted, tall, 7));
        growths.Add(MakeAway(ForestKinds.Swamp | ForestKinds.FireSwamp, swampy, 4));
        growths.Add(Make(ForestKinds.Spooky,
            TreeRecipes.MakeDeadCanopy(canopyWood with { Leaves = GameBlocks.Air.DefaultBlockState }), 2));
        AddBushes(growths);
        growths.Add(MakeAway(ForestKinds.DenseForest,
            new MegaOakFeature(oakWood, TreeRecipes.ForestOakHeight, false), 7));
        growths.Add(MakeAway(ForestKinds.Savannah,
            new MegaOakFeature(oakWood, TreeRecipes.SavannaOakHeight, false), 0));
        growths.Add(new ForestGrowth(ForestKinds.LeafyWoods & ~ForestKinds.Fireflies,
            Plant(new MegaCanopyFeature(canopyWood, false), 1, 0, 20)));
    }

    private static void AddBushes(List<ForestGrowth> growths)
    {
        var bush = new GroundBushFeature(GameBlocks.OakLog.DefaultBlockState, GameBlocks.OakLeaves.DefaultBlockState);
        growths.Add(new ForestGrowth(ForestKinds.Swamp | ForestKinds.FireSwamp, Plant(bush, 1, 1, 1, BushChance)));
        growths.Add(new ForestGrowth(ForestKinds.DenseForest, Plant(bush, 2, 2, 1, BushChance)));
    }

    private static void AddDarkWoods(List<ForestGrowth> growths)
    {
        Feature dark = TreeRecipes.MakeDark(
            TreePalette.Of(TwilightWoods.Dark, TwilightTrees.HardenedDarkLeaves), false);
        var bush = new GroundBushFeature(GameBlocks.OakLog.DefaultBlockState, GameBlocks.OakLeaves.DefaultBlockState);
        var mixed = new RandomFeature(dark,
            new FeatureChoice(0.2f, new GroundedFeature(new BirchFeature(false, false))),
            new FeatureChoice(0.2f, new GroundedFeature(new TreeFeature(false))),
            new FeatureChoice(0.4f, new GroundedFeature(bush)));
        growths.Add(MakeDark(mixed, 3, 10));
        growths.Add(MakeDark(dark, 8, 10));
        growths.Add(MakeDark(dark, 5, 16));
    }

    private static void AddEnchantedWoods(List<ForestGrowth> growths)
    {
        TreePalette rainbow = TreePalette.Of(TwilightWoods.TwilightOak, TwilightTrees.RainbowOakLeaves);
        var trees = new RandomFeature(new OakFeature(rainbow, new TreeClearance(1, 1, 1), false),
            new FeatureChoice(0.15f, new TreeFeature(false)),
            new FeatureChoice(0.15f, new BirchFeature(false, false)),
            new FeatureChoice(0.15f, new LargeOakFeature(rainbow, false)));
        growths.Add(MakeAway(ForestKinds.Enchanted, trees, 5));
    }

    private static void AddColdWoods(List<ForestGrowth> growths)
    {
        TreePalette spruceWood = TreePalette.Of(GameBlocks.SpruceLog, GameBlocks.SpruceLog, GameBlocks.SpruceLeaves);
        var megaSpruce = new MegaPineTreeFeature(false, true);
        growths.Add(MakeAway(ForestKinds.Highlands, new RandomFeature(megaSpruce,
            new FeatureChoice(0.25f, new BirchFeature(false, false)),
            new FeatureChoice(0.25f, new SpruceFeature(false)), new FeatureChoice(0.1f, new PineFeature())), 3));
        growths.Add(new ForestGrowth(ForestKinds.Snowy, new ForestPlacement
        {
            Feature = new RandomFeature(new SnowSpruceFeature(spruceWood),
                new FeatureChoice(0.33f, new OnDirtFeature(megaSpruce)),
                new FeatureChoice(0.125f, new WinterTreeFeature(spruceWood))),
            Spot = ForestSpot.Floor, Count = 10, Extra = 1, DeepestWater = 0,
            Ground = ground => ground.GetBlock() == GameBlocks.SnowBlock || TreeSpace.IsSoil(ground),
            Use = LandUse.Surface
        }));
    }

    private static ForestGrowth Make(uint kinds, Feature tree, int count) =>
        new(kinds, Plant(tree, count, 1, allowsLichTower: true));

    private static ForestGrowth MakeAway(uint kinds, Feature tree, int count) => new(kinds, Plant(tree, count, 1));

    private static ForestGrowth MakeDark(Feature tree, int count, int margin)
    {
        return new ForestGrowth(ForestKinds.Dark, new ForestPlacement
        {
            Feature = tree, Spot = ForestSpot.Floor, Count = count, Extra = 1, DeepestWater = 0,
            Use = LandUse.Surface, Margin = margin
        });
    }

    private static ForestPlacement Plant(Feature tree, int count, int extra, int rarity = 1, float chance = 0.1f,
        bool allowsLichTower = false)
    {
        return new ForestPlacement
        {
            Feature = tree, Spot = ForestSpot.Floor, Count = count, Extra = extra, ExtraChance = chance,
            Rarity = rarity, DeepestWater = 0, Ground = TreeSpace.IsSoil, Use = LandUse.Surface,
            AllowsLichTower = allowsLichTower
        };
    }
}

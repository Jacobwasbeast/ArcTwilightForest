using ArcTwilightForest.Landmarks;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.Mushrooms;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class MushroomGrowths
{
    internal static void Add(List<ForestGrowth> growths)
    {
        growths.Add(new ForestGrowth(ForestKinds.MushroomWoods, new ForestPlacement
        {
            Feature = new SoilPatchFeature(GameBlocks.Mycelium, GameBlocks.GrassBlock)
            {
                Smallest = 4, Largest = 6, Depth = 3
            },
            Spot = ForestSpot.Floor, Rarity = 3, Use = LandUse.Surface
        }));
        AddPatch(growths, ForestKinds.MushroomWoods, GameBlocks.BrownMushroom, 256);
        AddPatch(growths, ForestKinds.MushroomWoods, GameBlocks.RedMushroom, 512);
        AddPatch(growths, ForestKinds.MushroomWoods, GameBlocks.BrownMushroom, 4);
        AddPatch(growths, ForestKinds.MushroomWoods, GameBlocks.RedMushroom, 256);
        AddPatch(growths, ForestKinds.FireSwamp, GameBlocks.BrownMushroom, 2);
        AddPatch(growths, ForestKinds.MushroomWoods | ForestKinds.Fireflies, TwilightMushrooms.Mushgloom, 5,
            LandUse.Plants);
        AddPatch(growths, ForestKinds.Highlands, TwilightMushrooms.Mushgloom, 15);
        growths.Add(MakeTall(ForestKinds.MushroomWoods, new HugeMushroomFeature(), 1, 0));
        var brown = new CanopyMushroomFeature(GameBlocks.BrownMushroomBlock, MushroomCap.Flat, false);
        Block redCap = GameBlocks.RedMushroomBlock;
        var red = new RandomFeature(new CanopyMushroomFeature(redCap, MushroomCap.Classic, true),
            new FeatureChoice(0.01f, new CanopyMushroomFeature(redCap, MushroomCap.Flat, true)),
            new FeatureChoice(0.333f, new CanopyMushroomFeature(redCap, MushroomCap.Smooth, true)),
            new FeatureChoice(0.5f, new CanopyMushroomFeature(redCap, MushroomCap.Round, true)));
        growths.Add(MakeTall(ForestKinds.Mushrooms,
            new RandomFeature(null, new FeatureChoice(0.15f, brown), new FeatureChoice(0.05f, red)), 3, 1));
        growths.Add(MakeTall(ForestKinds.DenseMushrooms,
            new RandomFeature(null, new FeatureChoice(0.675f, brown), new FeatureChoice(0.225f, red)), 5, 1));
    }

    private static void AddPatch(List<ForestGrowth> growths, uint kinds, Block mushroom, int rarity,
        LandUse use = LandUse.None)
    {
        growths.Add(new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = new PlantPatchFeature(mushroom.DefaultBlockState), Rarity = rarity, Use = use
        }));
    }

    private static ForestGrowth MakeTall(uint kinds, Feature mushroom, int count, int extra)
    {
        return new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = mushroom, Spot = ForestSpot.Floor, Count = count, Extra = extra, DeepestWater = 0,
            Ground = TreeSpace.IsSoil, Use = LandUse.Surface
        });
    }
}

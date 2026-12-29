using ArcTwilightForest.Landmarks;
using System;
using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class GrassGrowths
{
    private const int GrassTries = 32;
    private const int DenseTries = 64;
    private const double FlowerScale = 48.0;

    private static readonly Block[] s_flowers =
    {
        GameBlocks.Poppy, GameBlocks.Dandelion, GameBlocks.RedTulip, GameBlocks.OrangeTulip, GameBlocks.PinkTulip,
        GameBlocks.WhiteTulip, GameBlocks.Cornflower, GameBlocks.LilyOfTheValley, GameBlocks.BlueOrchid,
        GameBlocks.Allium, GameBlocks.AzureBluet, GameBlocks.OxeyeDaisy
    };

    private static readonly Block[] s_otherFlowers =
    {
        GameBlocks.WhiteTulip, GameBlocks.PinkTulip, GameBlocks.OrangeTulip, GameBlocks.RedTulip,
        GameBlocks.Dandelion, GameBlocks.Poppy, GameBlocks.OxeyeDaisy, GameBlocks.AzureBluet, GameBlocks.Allium,
        GameBlocks.BlueOrchid, GameBlocks.LilyOfTheValley, GameBlocks.Cornflower
    };

    private static readonly Block[] s_tallFlowers =
    {
        GameBlocks.Lilac, GameBlocks.RoseBush, GameBlocks.Peony, GameBlocks.LilyOfTheValley
    };

    internal static void Add(List<ForestGrowth> growths)
    {
        BlockState grass = GameBlocks.Grass.DefaultBlockState;
        BlockState fern = GameBlocks.Fern.DefaultBlockState;
        BlockState largeFern = GameBlocks.LargeFern.DefaultBlockState;
        var tufts = new PlantPatchFeature(grass) { Tries = GrassTries };
        var jungle = new PlantPatchFeature((random, pos) => random.NextInt(4) == 0 ? fern : grass)
        {
            Tries = GrassTries
        };
        var taiga = new PlantPatchFeature((random, pos) => random.NextInt(5) == 0 ? grass : fern)
        {
            Tries = GrassTries
        };
        AddPatch(growths, ForestKinds.Grassy, new PlantPatchFeature(GameBlocks.TallGrass.DefaultBlockState), 5, 1);
        AddPatch(growths, ForestKinds.Grassy | ForestKinds.Enchanted, tufts, 1, 1, LandUse.Plants);
        AddPatch(growths, ForestKinds.Grassy, tufts, 1, 20, LandUse.Plants);
        AddPatch(growths, ForestKinds.Dark, tufts, 1, 10, LandUse.Plants);
        AddPatch(growths, ForestKinds.Clearing, tufts, 1, 2, LandUse.Plants);
        AddPatch(growths, ForestKinds.LeafyWoods | ForestKinds.Spooky, jungle, 1, 25,
            LandUse.Plants);
        AddPatch(growths, ForestKinds.FireSwamp | ForestKinds.Savannah | ForestKinds.Swamp, taiga, 1, 1,
            LandUse.Plants);
        AddPatch(growths, ForestKinds.Highlands, taiga, 1, 7, LandUse.Plants);
        AddPatch(growths, ForestKinds.DenseForest | ForestKinds.Forest | ForestKinds.Highlands,
            new PlantPatchFeature(largeFern), 5, 1);
        AddPatch(growths, ForestKinds.Enchanted, new PlantPatchFeature(fern) { Tries = DenseTries }, 1, 3,
            LandUse.Plants);
        AddPatch(growths, ForestKinds.Enchanted, new PlantPatchFeature(fern) { Tries = DenseTries }, 2, 1,
            LandUse.Plants);
        AddPatch(growths, ForestKinds.Enchanted, new PlantPatchFeature(largeFern) { Tries = DenseTries }, 1, 2,
            LandUse.Plants);
        AddCornerPatch(growths, ForestKinds.Enchanted, TwilightPlants.Fiddlehead, LandUse.None);
        AddCornerPatch(growths, ForestKinds.OpenWoods | ForestKinds.Spooky, TwilightRegistry.FindBlock("mayapple"),
            LandUse.Plants);
        AddFlowers(growths, ForestKinds.Clearing | ForestKinds.Enchanted | ForestKinds.Savannah, s_flowers);
        AddFlowers(growths, ForestKinds.LeafyWoods, s_otherFlowers);
        AddPatch(growths, ForestKinds.Clearing | ForestKinds.Fireflies, new PlantPatchFeature(PickTallFlower), 35, 1);
        AddPatch(growths, ForestKinds.Fireflies | ForestKinds.Spooky,
            new PlantPatchFeature(GameBlocks.Pumpkin.DefaultBlockState) { NeedsSoil = true }, 300, 1);
        AddDarkPlants(growths, grass);
    }

    private static void AddDarkPlants(List<ForestGrowth> growths, BlockState grass)
    {
        const int tries = 50;
        BlockState mushgloom = TwilightRegistry.FindBlock("mushgloom").DefaultBlockState;
        AddPatch(growths, ForestKinds.Dark, new DarkPatchFeature(grass) { Tries = DenseTries }, 1, 20);
        AddDark(growths, GameBlocks.DeadBush.DefaultBlockState, 3);
        AddDark(growths, mushgloom, 12);
        AddDark(growths, GameBlocks.BrownMushroom.DefaultBlockState, 3);
        AddDark(growths, GameBlocks.RedMushroom.DefaultBlockState, 3);
        AddPatch(growths, ForestKinds.Dark,
            new DarkPatchFeature(GameBlocks.Pumpkin.DefaultBlockState) { Tries = tries, NeedsSoil = true }, 30, 1);
        AddPatch(growths, ForestKinds.Highlands,
            new DarkPatchFeature(GameBlocks.Fern.DefaultBlockState) { Tries = DenseTries }, 3, 1);
    }

    private static void AddDark(List<ForestGrowth> growths, BlockState plant, int rarity)
    {
        const int tries = 50;
        AddPatch(growths, ForestKinds.Dark, new DarkPatchFeature(plant) { Tries = tries }, rarity, 1);
    }

    private static void AddPatch(List<ForestGrowth> growths, uint kinds, PlantPatchFeature patch, int rarity,
        int count, LandUse use = LandUse.None)
    {
        growths.Add(new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = patch, Rarity = rarity, Count = count, Use = use
        }));
    }

    private static void AddCornerPatch(List<ForestGrowth> growths, uint kinds, Block plant, LandUse use)
    {
        growths.Add(new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = new PlantPatchFeature(plant.DefaultBlockState), StartsAtCorner = true, Use = use
        }));
    }

    private static void AddFlowers(List<ForestGrowth> growths, uint kinds, Block[] flowers)
    {
        growths.Add(new ForestGrowth(kinds, new ForestPlacement
        {
            Feature = new PlantPatchFeature((random, pos) => PickFlower(flowers, pos)) { Tries = GrassTries, Rise = 7 },
            Count = 3, Chance = 0.5f, Use = LandUse.Plants
        }));
    }

    private static BlockState PickFlower(Block[] flowers, BlockPos pos)
    {
        double noise = Biome.BiomeInfoNoise.GetValue(pos.X / FlowerScale, pos.Z / FlowerScale);
        int index = Math.Clamp((int)((1.0 + noise) / 2.0 * flowers.Length), 0, flowers.Length - 1);
        return flowers[index].DefaultBlockState;
    }

    private static BlockState PickTallFlower(Random random, BlockPos pos)
    {
        return s_tallFlowers[random.NextInt(s_tallFlowers.Length)].DefaultBlockState;
    }
}

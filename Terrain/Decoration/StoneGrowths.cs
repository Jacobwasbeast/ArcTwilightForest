using System.Collections.Generic;
using ArcTwilightForest.Terrain.Features;
using ConsolesForever.Blocks;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class StoneGrowths
{
    private const int LargeVein = 16;
    private const int StoneSpan = 64;

    internal static void Add(List<ForestGrowth> growths)
    {
        const uint banks = ForestKinds.Grassy | ForestKinds.Enchanted | ForestKinds.Lake | ForestKinds.Stream;
        AddBank(growths, banks, new SandFeature(GameBlocks.Sand, 7), 3);
        AddBank(growths, banks, new ClayFeature(4), 1);
        AddBank(growths, banks, new SandFeature(GameBlocks.Gravel, 6), 1);
        AddOre(growths, GameBlocks.CoalOre, LargeVein, 20, 127);
        AddOre(growths, GameBlocks.IronOre, 9, 20, 63);
        AddOre(growths, GameBlocks.GoldOre, 9, 2, 31);
        AddOre(growths, GameBlocks.RedstoneOre, 8, 8, 15);
        AddOre(growths, GameBlocks.DiamondOre, 8, 1, 15);
        AddOre(growths, GameBlocks.LapisOre, 7, 2, 30);
        AddStone(growths, GameBlocks.Andesite);
        AddStone(growths, GameBlocks.Diorite);
        AddStone(growths, GameBlocks.Granite);
        growths.Add(new ForestGrowth(ForestKinds.Highlands, new ForestPlacement
        {
            Feature = new BlockBlobFeature(GameBlocks.MossyCobblestone, 0), Spot = ForestSpot.Floor, Count = 2
        }));
    }

    private static void AddBank(List<ForestGrowth> growths, uint kinds, Feature feature, int count)
    {
        growths.Add(new ForestGrowth(kinds,
            new ForestPlacement { Feature = feature, Spot = ForestSpot.Floor, Count = count }));
    }

    private static void AddOre(List<ForestGrowth> growths, Block ore, int size, int repeats, int highest)
    {
        growths.Add(new ForestGrowth(ForestKinds.Everywhere, new ForestPlacement
        {
            Feature = new OreFeature(ore.DefaultBlockState, size), Spot = ForestSpot.Depth, Repeats = repeats,
            Highest = highest + TerrainHeights.SeaLevel
        }));
    }

    private static void AddStone(List<ForestGrowth> growths, Block stone)
    {
        growths.Add(new ForestGrowth(ForestKinds.Everywhere, new ForestPlacement
        {
            Feature = new OreFeature(stone.DefaultBlockState, LargeVein), Spot = ForestSpot.MiddleDepth, Rarity = 10,
            Repeats = 5, Lowest = TerrainHeights.SeaLevel - StoneSpan, Highest = TerrainHeights.SeaLevel + StoneSpan
        }));
    }
}

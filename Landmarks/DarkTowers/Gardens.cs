using System.Collections.Generic;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class Gardens
{
    private const int EmptyPotRarity = 10;

    private static readonly Tag<Block> s_pots = TagRegistry.Block(TwilightRegistry.Id("dark_tower_allowed_pots"));

    private static readonly BlockState[] s_crops =
    {
        GameBlocks.NetherWart.DefaultBlockState, FindBush("blightberry"), FindBush("duskberry"),
        FindBush("skyberry"), FindBush("stingberry")
    };

    internal static void BuildWartFarm(PieceCanvas canvas, Random random, int y, int cageHeight)
    {
        BlockState sand = GameBlocks.SoulSand.DefaultBlockState;
        TowerFurniture.BuildFrame(canvas, 12, y, 9, 4, 4, 7, true);
        canvas.Fill(sand, 13, y + 1, 10, 14, y + 1, 14);
        canvas.Fill(s_crops[random.NextInt(s_crops.Length)], 13, y + 2, 10, 14, y + 2, 14);
        canvas.Fill(sand, 13, y + 4, 10, 14, y + 4, 14);
        TowerFurniture.BuildFrame(canvas, 5, y, 12, 3, cageHeight, 3, true);
        canvas.Set(TowerBlocks.Towerwood, 6, y + 1, 13);
        canvas.Set(TowerBlocks.Towerwood, 6, y + cageHeight, 13);
        canvas.SetSpawner(EntityType.Blaze, 6, y + 3, 13);
        TowerDamage.Strike(canvas, random, 12, y, 3, 2);
    }

    internal static void BuildGreenhouse(PieceCanvas canvas, Random random, int y)
    {
        BuildPotCase(canvas, random, y);
        BuildBench(canvas, y);
        foreach (int z in new[] { 7, 10 })
        {
            canvas.Set(TowerBlocks.MakeStair(Direction.East, true), 12, y + 1, z);
            canvas.Fill(TowerBlocks.TopSlab, 13, y + 1, z, 14, y + 1, z);
            canvas.Set(TowerBlocks.MakeStair(Direction.West, true), 15, y + 1, z);
            for (int x = 12; x <= 15; ++x)
                canvas.Set(PickPot(random), x, y + 2, z);
        }

        TowerFurniture.BuildPlanter(canvas, random, 6, y + 1, 12);
    }

    private static void BuildPotCase(PieceCanvas canvas, Random random, int y)
    {
        TowerFurniture.BuildFrame(canvas, 12, y, 12, 4, 4, 4, true);
        canvas.Fill(TowerBlocks.Towerwood, 13, y + 1, 13, 14, y + 1, 14);
        canvas.Fill(TowerBlocks.Towerwood, 13, y + 4, 13, 14, y + 4, 14);
        for (int x = 13; x <= 14; ++x)
        for (int z = 13; z <= 14; ++z)
            canvas.Set(PickPot(random), x, y + 2, z);
    }

    private static void BuildBench(PieceCanvas canvas, int y)
    {
        TowerFurniture.BuildPost(canvas, 12, y, 4);
        TowerFurniture.BuildPost(canvas, 15, y, 4);
        canvas.Set(TowerBlocks.MakeStair(Direction.East, true), 13, y + 1, 4);
        canvas.Set(TowerBlocks.MakeStair(Direction.West, true), 14, y + 1, 4);
        canvas.SetChest(TowerTreasure.Loot, 13, y + 2, 4);
        canvas.Set(GameBlocks.CraftingTable.DefaultBlockState, 14, y + 2, 4);
    }

    private static BlockState PickPot(Random random)
    {
        List<Block> pots = s_pots.Values();
        bool isEmpty = random.NextInt(EmptyPotRarity) == 0 || pots.Count == 0;
        return isEmpty ? GameBlocks.FlowerPot.DefaultBlockState : pots[random.NextInt(pots.Count)].DefaultBlockState;
    }

    private static BlockState FindBush(string berry) =>
        TwilightRegistry.FindBlock(berry + "_bush").DefaultBlockState;
}

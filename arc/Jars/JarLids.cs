using System;
using System.Collections.Generic;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Jars;

internal static class JarLids
{
    private const int October = 10;
    private const int November = 11;
    private const int FirstPumpkinDay = 20;
    private const int LastPumpkinDay = 3;

    private static readonly HashSet<Item> s_lids = new();

    internal static IReadOnlyCollection<Item> All => s_lids;

    private static Item Pumpkin => Item.ByBlock(GameBlocks.Pumpkin);

    internal static void Register()
    {
        foreach (WoodSet wood in TwilightWoods.All)
            Add(wood.Log, wood.StrippedLog);
        Add(GameBlocks.OakLog, GameBlocks.StrippedOakLog, GameBlocks.SpruceLog, GameBlocks.StrippedSpruceLog,
            GameBlocks.BirchLog, GameBlocks.StrippedBirchLog, GameBlocks.JungleLog, GameBlocks.StrippedJungleLog,
            GameBlocks.AcaciaLog, GameBlocks.StrippedAcaciaLog, GameBlocks.DarkOakLog, GameBlocks.StrippedDarkOakLog,
            GameBlocks.CrimsonStem, GameBlocks.StrippedCrimsonStem, GameBlocks.WarpedStem,
            GameBlocks.StrippedWarpedStem, GameBlocks.Pumpkin);
    }

    internal static bool CanSwapTo(Item item)
    {
        return s_lids.Contains(item) && (item != Pumpkin || IsPumpkinSeason(DateTime.Now));
    }

    private static bool IsPumpkinSeason(DateTime date)
    {
        return date.Month == October && date.Day >= FirstPumpkinDay ||
               date.Month == November && date.Day <= LastPumpkinDay;
    }

    private static void Add(params Block[] blocks)
    {
        foreach (Block block in blocks)
            s_lids.Add(Item.ByBlock(block));
    }
}

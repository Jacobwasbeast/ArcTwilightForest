using System;
using System.Collections.Generic;
using ArcTwilightForest.Giants;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Loot;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Gear;

internal static class GiantDig
{
    [ThreadStatic] private static bool t_isDigging;
    [ThreadStatic] private static bool t_isWhole;
    [ThreadStatic] private static bool t_hasDropped;

    internal static bool Start(Level level, Player player, BlockPos pos, BlockState state, BlockEntity blockEntity)
    {
        if (t_isDigging || player is not ServerPlayer digger || state.GetBlock() is GiantBlock ||
            player.GetMainHandItem().GetItem() is not GiantPickaxeItem || !player.CanDestroy(state))
            return true;
        t_isDigging = true;
        t_isWhole = IsWhole(level, pos, state.GetBlock());
        t_hasDropped = false;
        try
        {
            digger.GameMode.DestroyBlock(pos);
            for (int i = 0; i < GiantBlock.Volume; ++i)
            {
                BlockPos part = GiantBlock.GetPart(pos, i);
                if (level.GetBlock(part) == state.GetBlock())
                    digger.GameMode.DestroyBlock(part);
            }
        }
        finally
        {
            t_isDigging = false;
        }

        return false;
    }

    internal static void Merge(BlockState state, LootTableContext context, List<ItemInstance> drops)
    {
        if (!t_isDigging || !t_isWhole || drops.Count == 0 ||
            TwilightGiants.FindGiant(Block.ByItem(drops[0].GetItem())) is not { } giant)
            return;
        drops.Clear();
        if (!t_hasDropped)
            drops.Add(new ItemInstance(giant));
        t_hasDropped = true;
    }

    private static bool IsWhole(Level level, BlockPos pos, Block block)
    {
        for (int i = 0; i < GiantBlock.Volume; ++i)
            if (level.GetBlock(GiantBlock.GetPart(pos, i)) != block)
                return false;
        return true;
    }
}

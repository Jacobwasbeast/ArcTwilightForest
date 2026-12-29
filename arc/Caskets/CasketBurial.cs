using System.Collections.Generic;
using ArcTwilightForest.Charms;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Caskets;

internal static class CasketBurial
{
    private const int LowestSpot = 2;
    private const int GapSlots = 4;
    private const int NameLength = 12;
    private const int JokeChance = 1000;
    private const float WearChance = 0.15f;
    private const string Joke = "Costco Casket";

    internal static bool IsCasket(ItemInstance stack) =>
        !stack.IsEmpty() && stack.GetItem() == Item.ByBlock(TwilightCaskets.Keepsake);

    internal static bool Bury(ServerPlayer player)
    {
        if (!CarriesOther(player.Inventory))
            return false;
        ItemInstance casket = CharmPouch.Take(player, Item.ByBlock(TwilightCaskets.Keepsake));
        if (casket.IsEmpty())
            return false;
        Level level = player.Level;
        BlockPos pos = FindSpot(level, player.GetCommandSenderBlockPosition());
        level.SetBlockAndUpdate(pos, ChooseState(level, KeepsakeCasketBlock.GetWear(casket)));
        if (level.GetBlockEntity(pos) is not CasketBlockEntity chest)
            return false;
        string owner = player.GetName();
        if (owner.Length > NameLength)
            owner = owner[..NameLength];
        chest.SetCustomName(owner + "'s " + (level.Random.NextInt(JokeChance) == 0 ? Joke : chest.GetName()), "",
            false, false);
        Fill(chest, player.Inventory);
        return true;
    }

    internal static void KeepLoneCasket(Player player, Inventory kept)
    {
        for (uint i = 0; i < player.Inventory.GetContainerSize(); ++i)
        {
            ItemInstance stack = player.Inventory.GetItem(i);
            if (!IsCasket(stack))
                continue;
            player.Inventory.SetItem(i, ItemInstance.Empty);
            if (kept.GetItem(i).IsEmpty())
                kept.SetItem(i, stack);
            else
                kept.Add(stack);
        }
    }

    private static bool CarriesOther(Inventory inventory)
    {
        for (uint i = 0; i < inventory.GetContainerSize(); ++i)
            if (!inventory.GetItem(i).IsEmpty() && !IsCasket(inventory.GetItem(i)))
                return true;
        return false;
    }

    private static BlockPos FindSpot(Level level, BlockPos pos)
    {
        int top = level.GetMaxBuildHeight() - 1;
        int y = System.Math.Clamp(pos.Y, LowestSpot, top);
        while (y < top && !level.GetBlock(new BlockPos(pos.X, y, pos.Z))
                   .MayReplaceWithPlace(level, new BlockPos(pos.X, y, pos.Z)))
            ++y;
        return new BlockPos(pos.X, y, pos.Z);
    }

    private static BlockState ChooseState(Level level, int wear)
    {
        if (level.Random.NextFloat() <= WearChance)
            ++wear;
        BlockState state = wear > KeepsakeCasketBlock.MostWear
            ? TwilightCaskets.SkullChest.DefaultBlockState
            : TwilightCaskets.Keepsake.DefaultBlockState.SetValue(KeepsakeCasketBlock.Wear, wear);
        return state.SetValue(CasketBlock.Facing, Direction.From2DDataValue(level.Random.NextInt(4)));
    }

    private static void Fill(CasketBlockEntity chest, Inventory inventory)
    {
        var order = new List<ItemInstance>((int)chest.GetContainerSize());
        for (int i = inventory.Armor.Items.Length - 1; i >= 0; --i)
            order.Add(inventory.Armor.Items[i]);
        for (int i = 0; i < GapSlots; ++i)
            order.Add(ItemInstance.Empty);
        order.Add(inventory.Offhand.Items[0]);
        int hotbar = Inventory.GetSelectionSize();
        for (int i = 0; i < inventory.Items.Items.Length; ++i)
            order.Add(inventory.Items.Items[(i + hotbar) % inventory.Items.Items.Length]);
        for (int i = 0; i < order.Count; ++i)
            chest.SetItem((uint)i, order[i]);
        inventory.ClearContent();
    }
}

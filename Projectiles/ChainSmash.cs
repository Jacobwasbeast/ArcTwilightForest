using System;
using Arc.Api.Event.Player;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Enchanting;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

internal static class ChainSmash
{
    internal const int Most = 12;

    private static readonly Tag<Block> s_unbreakable =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":block_and_chain_never_breaks"));

    private static readonly Item[] s_equals = { Items.WoodenPickaxe, Items.StonePickaxe, Items.IronPickaxe };

    internal static bool CanBreak(Player player, BlockPos pos, ItemInstance stack)
    {
        int level = DestructionEnchantment.GetLevel(stack);
        if (player == null || level <= 0 || !player.Abilities.MayBuild)
            return false;
        BlockState state = player.Level.GetBlockState(pos);
        return state.GetMaterial() != Material.Air && state.GetDestroySpeed(player.Level, pos) >= 0.0f &&
               !s_unbreakable.Contains(state.GetBlock()) &&
               (state.GetMaterial().IsAlwaysDestroyable() ||
                new ItemInstance(s_equals[Math.Min(level, s_equals.Length) - 1]).CanDestroySpecial(state));
    }

    internal static int Smash(Player player, BlockPos center, ItemInstance stack, int smashed)
    {
        for (int x = -1; x <= 1; ++x)
        for (int z = -1; z <= 1; ++z)
        {
            BlockPos pos = center.Offset(x, 0, z);
            if (smashed < Most && CanBreak(player, pos, stack) && TryBreak(player, pos, stack))
                ++smashed;
        }

        return smashed;
    }

    private static bool TryBreak(Player player, BlockPos pos, ItemInstance stack)
    {
        Level level = player.Level;
        BlockState state = level.GetBlockState(pos);
        BlockEntity blockEntity = level.GetBlockEntity(pos);
        if (!PlayerBlockBreakEvents.Before.Invoker()(level, player, pos, state, blockEntity))
            return false;
        level.DestroyBlock(pos, false);
        if (!player.Abilities.Instabuild)
            state.GetBlock().PlayerDestroy(level, player, pos, state, blockEntity, stack);
        return true;
    }
}

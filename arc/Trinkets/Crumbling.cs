using System.Collections.Generic;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Trinkets;

internal static class Crumbling
{
    private const float WearChance = 0.2f;
    private const float VanishChance = 0.05f;

    private static readonly Dictionary<Block, Block> s_worn = new();
    private static readonly HashSet<Block> s_vanishing = new();

    internal static void Register()
    {
        foreach (Block block in new[]
                 {
                     GameBlocks.Andesite, GameBlocks.Diorite, GameBlocks.Granite, GameBlocks.Clay, GameBlocks.Dirt,
                     GameBlocks.Gravel, GameBlocks.Sand, GameBlocks.RedSand
                 })
            s_vanishing.Add(block);
        s_worn.Add(GameBlocks.CoarseDirt, GameBlocks.Dirt);
        s_worn.Add(GameBlocks.GrassBlock, GameBlocks.Dirt);
        s_worn.Add(GameBlocks.Mycelium, GameBlocks.Dirt);
        s_worn.Add(GameBlocks.Podzol, GameBlocks.Dirt);
        s_worn.Add(GameBlocks.Stone, GameBlocks.Cobblestone);
        s_worn.Add(GameBlocks.Cobblestone, GameBlocks.Gravel);
        s_worn.Add(GameBlocks.Sandstone, GameBlocks.Sand);
        s_worn.Add(GameBlocks.RedSandstone, GameBlocks.RedSand);
        s_worn.Add(GameBlocks.StoneBricks, GameBlocks.CrackedStoneBricks);
        s_worn.Add(GameBlocks.InfestedStoneBricks, GameBlocks.InfestedCrackedStoneBricks);
        s_worn.Add(GameBlocks.NetherBricks, GameBlocks.CrackedNetherBricks);
        s_worn.Add(GameBlocks.PolishedBlackstoneBricks, GameBlocks.CrackedPolishedBlackstoneBricks);
        s_worn.Add(GameBlocks.CrackedPolishedBlackstoneBricks, GameBlocks.Blackstone);
        Add("castle_brick", "cracked_castle_brick");
        Add("cracked_castle_brick", "worn_castle_brick");
        Add("castle_brick_stairs", "cracked_castle_brick_stairs");
        Add("deadrock", "cracked_deadrock");
        Add("cracked_deadrock", "weathered_deadrock");
        Add("etched_nagastone", "cracked_etched_nagastone");
        Add("nagastone_pillar", "cracked_nagastone_pillar");
        Add("nagastone_stairs_left", "cracked_nagastone_stairs_left");
        Add("nagastone_stairs_right", "cracked_nagastone_stairs_right");
        Add("mazestone_brick", "cracked_mazestone");
        Add("towerwood", "cracked_towerwood");
        Add("underbrick", "cracked_underbrick");
    }

    internal static bool CanCrumble(Block block) => s_vanishing.Contains(block) || s_worn.ContainsKey(block);

    internal static bool TryCrumble(Level level, BlockPos pos, Player player)
    {
        BlockState state = level.GetBlockState(pos);
        Block block = state.GetBlock();
        if (!s_vanishing.Contains(block))
            return s_worn.ContainsKey(block) && level.Random.NextFloat() < WearChance && WearDown(level, pos, state);
        if (level.Random.NextFloat() >= VanishChance || !player.CanDestroy(state))
            return false;
        level.RemoveBlock(pos);
        block.PlayerDestroy(level, player, pos, state, null, ItemInstance.Empty);
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
        return true;
    }

    internal static void Crumble(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (!WearDown(level, pos, state))
            level.DestroyBlock(pos, true);
    }

    private static bool WearDown(Level level, BlockPos pos, BlockState state)
    {
        if (!s_worn.TryGetValue(state.GetBlock(), out Block worn))
            return false;
        level.SetBlockAndUpdate(pos, StateCopy.Carry(state, worn));
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
        return true;
    }

    private static void Add(string block, string worn) =>
        s_worn.Add(TwilightRegistry.FindBlock(block), TwilightRegistry.FindBlock(worn));
}

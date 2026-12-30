using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Magnets;

internal static class OreVeins
{
    private const int LargestVein = 24;

    private static readonly Tag<Block> s_stoneOres = TagRegistry.Block(new Identifier("c:ores_in_ground/stone"));

    private static readonly Tag<Block> s_netherOres =
        TagRegistry.Block(new Identifier("c:ores_in_ground/netherrack"));

    private static readonly Tag<Block> s_rootOres = TagRegistry.Block(new Identifier("c:ores_in_ground/root"));

    private static readonly Tag<Block> s_swapped =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":ore_magnet/ore_safe_replace_block"));

    internal static List<BlockPos> Pull(Level level, BlockPos from, BlockPos to, Tag<Block> ignored)
    {
        var moved = new List<BlockPos>();
        BlockPos surface = from;
        bool isAtSurface = false;
        var line = new VoxelLine(from, to);
        while (line.MoveNext())
        {
            BlockPos pos = line.Current;
            BlockState state = level.GetBlockState(pos);
            if (!isAtSurface)
            {
                isAtSurface = s_swapped.Contains(state.GetBlock());
                surface = pos;
                continue;
            }

            Block ground = FindGround(state.GetBlock());
            if (ground == null || ignored.Contains(state.GetBlock()) || level.GetBlockEntity(pos) != null)
                continue;
            MoveVein(level, pos, state, surface, ground.DefaultBlockState, moved);
            break;
        }

        return moved;
    }

    private static void MoveVein(Level level, BlockPos found, BlockState ore, BlockPos surface, BlockState ground,
        List<BlockPos> moved)
    {
        var vein = new List<BlockPos>();
        FindVein(level, found, ore, vein);
        BlockPos offset = surface.Subtract(found);
        foreach (BlockPos pos in vein)
        {
            BlockPos target = pos.Offset(offset.X, offset.Y, offset.Z);
            BlockState replaced = level.GetBlockState(target);
            if (!s_swapped.Contains(replaced.GetBlock()) && !TreeSpace.IsOpen(replaced))
                continue;
            level.SetBlock(pos, ground, Block.UpdateClients, false);
            level.SetBlock(target, ore, Block.UpdateClients, false);
            moved.Add(target);
        }
    }

    private static void FindVein(Level level, BlockPos pos, BlockState ore, List<BlockPos> vein)
    {
        if (vein.Count >= LargestVein || level.GetBlockState(pos) != ore || vein.Contains(pos))
            return;
        vein.Add(pos);
        foreach (Direction direction in Direction.Values)
            FindVein(level, pos.Relative(direction), ore, vein);
    }

    private static Block FindGround(Block ore)
    {
        if (s_stoneOres.Contains(ore))
            return GameBlocks.Stone;
        if (s_netherOres.Contains(ore) || ore == GameBlocks.AncientDebris)
            return GameBlocks.Netherrack;
        return s_rootOres.Contains(ore) ? TwilightWoods.Root : null;
    }
}

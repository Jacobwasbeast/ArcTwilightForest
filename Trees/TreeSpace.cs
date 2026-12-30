using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Trees;

internal static class TreeSpace
{
    private static readonly Tag<Block> s_flowers = TagRegistry.Block(new Identifier("minecraft:flowers"));
    private static readonly Tag<Block> s_logs = TagRegistry.Block(new Identifier("minecraft:logs"));

    private static readonly Tag<Block> s_ground =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":worldgen_replaceables"));

    private static readonly Tag<Block> s_skippedByRoots =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":tree_roots_skip"));

    internal static bool IsLog(BlockState state) => s_logs.Contains(state.GetBlock());

    internal static bool IsOpen(BlockState state)
    {
        Material material = state.GetMaterial();
        return material == Material.Air || material.IsReplaceable();
    }

    internal static bool IsFree(BlockState state)
    {
        Material material = state.GetMaterial();
        return material == Material.Air || material == Material.Leaves || material == Material.Water ||
               material == Material.ReplaceablePlant || material == Material.ReplaceableFireproofPlant ||
               material == Material.Plant && s_flowers.Contains(state.GetBlock());
    }

    internal static bool IsGround(BlockState state) => IsOpen(state) || s_ground.Contains(state.GetBlock());

    internal static bool IsGroundOrFlower(BlockState state) => IsGround(state) || s_flowers.Contains(state.GetBlock());

    internal static bool IsSoil(BlockState state)
    {
        Block block = state.GetBlock();
        return block == GameBlocks.GrassBlock || block == GameBlocks.Farmland || DirtBlock.IsDirt(block);
    }

    internal static bool FindSoil(Level level, BlockPos origin, int lowest, out BlockPos foot)
    {
        for (foot = origin; foot.Y > lowest; foot = foot.Below())
        {
            BlockState ground = level.GetBlockState(foot.Below());
            if (IsSoil(ground))
                return true;
            if (ground.GetMaterial() == Material.Stone || ground.GetMaterial() == Material.Sand)
                return false;
        }

        return false;
    }

    internal static bool IsSkippedByRoots(BlockState state) => s_skippedByRoots.Contains(state.GetBlock());

    internal static bool CanRootGrowIn(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return IsOpen(state) ? HasSolidNeighbor(level, pos) : IsGround(state);
    }

    internal static bool HasOpenSideOrTop(Level level, BlockPos pos)
    {
        foreach (Direction direction in Direction.Values)
        {
            if (direction != Direction.Down && IsOpen(level.GetBlockState(pos.Relative(direction))))
                return true;
        }

        return false;
    }

    internal static bool HasAirAround(Level level, BlockPos pos)
    {
        foreach (Direction direction in Direction.Values)
        {
            if (direction != Direction.Down && level.IsEmptyBlock(pos.Relative(direction)))
                return true;
        }

        return false;
    }

    private static bool HasSolidNeighbor(Level level, BlockPos pos)
    {
        foreach (Direction direction in Direction.Values)
        {
            if (!IsOpen(level.GetBlockState(pos.Relative(direction))))
                return true;
        }

        return false;
    }
}

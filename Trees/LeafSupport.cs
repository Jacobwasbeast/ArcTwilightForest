using System;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Trees;

internal sealed class LeafSupport
{
    internal const int Reach = 6;

    private const int Width = 2 * Reach + 1;
    private const int CellCount = Width * Width * Width;

    private static readonly Tag<Block> s_logs = TagRegistry.Block(new Identifier("minecraft:logs"));

    [ThreadStatic] private static LeafSupport t_search;

    private readonly int[] _visits = new int[CellCount];
    private readonly BlockPos[] _queue = new BlockPos[CellCount];
    private int _visit;

    internal static bool IsLog(Block block) => s_logs.Contains(block);

    internal static bool IsHeld(Level level, BlockPos leaf, Predicate<Block> holds)
    {
        t_search ??= new LeafSupport();
        return t_search.FindsStem(level, leaf, holds);
    }

    internal static void CheckAround(Level level, BlockPos log)
    {
        if (level.IsClientSide || !level.HasChunksAt(log, Reach))
            return;
        for (int x = -Reach; x <= Reach; ++x)
        {
            int depth = Reach - Math.Abs(x);
            for (int z = -depth; z <= depth; ++z)
            {
                int height = depth - Math.Abs(z);
                for (int y = -height; y <= height; ++y)
                    Check(level, log.Offset(x, y, z));
            }
        }
    }

    private static void Check(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetMaterial() == Material.Leaves && !state.GetValue(LeafBlock.CheckDecay))
            level.SetBlock(pos, state.SetValue(LeafBlock.CheckDecay, true), Block.UpdateInvisible, false);
    }

    private bool FindsStem(Level level, BlockPos leaf, Predicate<Block> holds)
    {
        ++_visit;
        _visits[CellOf(BlockPos.Zero)] = _visit;
        _queue[0] = leaf;
        int first = 0;
        int end = 1;
        for (int step = 1; step <= Reach; ++step)
        {
            for (int last = end; first < last; ++first)
            {
                foreach (Direction direction in Direction.Values)
                {
                    BlockPos next = _queue[first].Relative(direction);
                    int cell = CellOf(next.Subtract(leaf));
                    if (_visits[cell] == _visit)
                        continue;
                    _visits[cell] = _visit;
                    BlockState state = level.GetBlockState(next);
                    if (state.GetMaterial() == Material.Leaves)
                        _queue[end++] = next;
                    else if (state.GetMaterial() == Material.Wood && holds(state.GetBlock()))
                        return true;
                }
            }
        }

        return false;
    }

    private static int CellOf(BlockPos offset)
    {
        return ((offset.X + Reach) * Width + offset.Y + Reach) * Width + offset.Z + Reach;
    }
}

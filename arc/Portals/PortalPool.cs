using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Portals;

internal static class PortalPool
{
    private const int SmallestPool = 4;
    private const int LargestPool = 64;

    private static readonly Tag<Block> s_edge =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":portal/edge"));
    private static readonly Tag<Block> s_decoration =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":portal/decoration"));
    private static readonly Tag<Block> s_fluid =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":portal/fluid"));

    internal static Direction[] Sides { get; } =
    {
        Direction.South, Direction.West, Direction.North, Direction.East
    };

    internal static bool IsEdge(BlockState state) => s_edge.Contains(state.GetBlock());

    internal static bool CanFormIn(BlockState state)
    {
        return s_fluid.Contains(state.GetBlock()) ||
               state.GetBlock() == TwilightPortals.Portal && state.GetValue(TwilightPortalBlock.OneWay);
    }

    internal static List<BlockPos> Find(Level level, BlockPos start)
    {
        BlockState fluid = level.GetBlockState(start);
        if (!CanFormIn(fluid) || !ForestPlantBlock.HasSolidTop(level, start.Below()))
            return null;
        var pool = new List<BlockPos> { start };
        var seen = new HashSet<BlockPos> { start };
        for (int i = 0; i < pool.Count; ++i)
        {
            foreach (Direction side in Sides)
            {
                BlockPos pos = pool[i].Relative(side);
                if (!seen.Add(pos))
                    continue;
                BlockState state = level.GetBlockState(pos);
                if (state == fluid && ForestPlantBlock.HasSolidTop(level, pos.Below()))
                    pool.Add(pos);
                else if (!IsEdge(state) || !s_decoration.Contains(level.GetBlockState(pos.Above()).GetBlock()))
                    return null;
                if (pool.Count > LargestPool)
                    return null;
            }
        }

        return pool.Count < SmallestPool ? null : pool;
    }
}

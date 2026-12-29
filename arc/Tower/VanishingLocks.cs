using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Tower;

internal static class VanishingLocks
{
    private const int MostChecked = 512;

    internal static bool Hold(Level level, BlockPos start)
    {
        var waiting = new Queue<BlockPos>();
        var seen = new HashSet<BlockPos> { start };
        waiting.Enqueue(start);
        for (int i = 0; i < MostChecked && waiting.Count > 0; ++i)
        {
            BlockPos pos = waiting.Dequeue();
            BlockState state = level.GetBlockState(pos);
            if (state.GetBlock() is LockedVanishingBlock && state.GetValue(LockedVanishingBlock.Locked))
                return true;
            if (state.GetBlock() is not VanishingBlock)
                continue;
            foreach (Direction side in Direction.Values)
            {
                BlockPos next = pos.Relative(side);
                if (seen.Add(next))
                    waiting.Enqueue(next);
            }
        }

        return false;
    }
}

using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Geometry;

internal static class BlockBox
{
    internal static IEnumerable<BlockPos> Each(BlockPos low, BlockPos high)
    {
        for (int x = low.X; x <= high.X; ++x)
        for (int y = low.Y; y <= high.Y; ++y)
        for (int z = low.Z; z <= high.Z; ++z)
            yield return new BlockPos(x, y, z);
    }

    internal static bool Contains(BlockPos low, BlockPos high, BlockPos pos) =>
        pos.X >= low.X && pos.X <= high.X && pos.Y >= low.Y && pos.Y <= high.Y && pos.Z >= low.Z && pos.Z <= high.Z;
}

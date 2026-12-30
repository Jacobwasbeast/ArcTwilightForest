using ArcTwilightForest.Landmarks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Portals;

internal static class PortalSafety
{
    private const int Step = 16;
    private const int SearchSteps = 64;

    internal static bool IsSafe(Level level, BlockPos pos)
    {
        LandmarkAtlas atlas = LandmarkAtlas.Of(level);
        if (atlas == null)
            return true;
        if (!IsFree(level, atlas, pos))
            return false;
        foreach (Direction side in PortalPool.Sides)
        {
            if (!IsFree(level, atlas, pos.Relative(side, Step)))
                return false;
        }

        return true;
    }

    internal static BlockPos FindSafe(Level level, BlockPos wanted)
    {
        if (IsSafe(level, wanted))
            return wanted;
        for (int ring = 1; ring <= SearchSteps; ++ring)
        {
            for (int along = 1 - ring; along <= ring; ++along)
            {
                if (TryStep(level, wanted, ring, along, out BlockPos found) ||
                    TryStep(level, wanted, -ring, -along, out found) ||
                    TryStep(level, wanted, -along, ring, out found) ||
                    TryStep(level, wanted, along, -ring, out found))
                    return found;
            }
        }

        return wanted;
    }

    private static bool TryStep(Level level, BlockPos wanted, int stepX, int stepZ, out BlockPos found)
    {
        found = wanted.Offset(stepX * Step, 0, stepZ * Step);
        return IsSafe(level, found);
    }

    private static bool IsFree(Level level, LandmarkAtlas atlas, BlockPos pos)
    {
        double x = pos.X;
        double z = pos.Z;
        level.ClampWithinLevelBounds(ref x, ref z, 0.0);
        return (int)x == pos.X && (int)z == pos.Z && !atlas.HasLandmark(pos.X >> 4, pos.Z >> 4);
    }
}

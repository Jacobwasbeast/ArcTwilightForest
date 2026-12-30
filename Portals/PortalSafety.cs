using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Progression;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Portals;

internal static class PortalSafety
{
    private const int Step = 16;
    private const int SearchSteps = 64;

    internal static bool IsSafe(Level level, BlockPos pos, Player traveller = null)
    {
        LandmarkAtlas atlas = LandmarkAtlas.Of(level);
        if (atlas == null)
            return true;
        if (!IsFree(level, atlas, pos, traveller))
            return false;
        foreach (Direction side in PortalPool.Sides)
        {
            if (!IsFree(level, atlas, pos.Relative(side, Step), traveller))
                return false;
        }

        return true;
    }

    internal static BlockPos FindSafe(ServerLevel level, BlockPos wanted, Player traveller)
    {
        Player bound = ProgressionRule.IsEnforced(level) ? traveller : null;
        if (IsSafe(level, wanted, bound))
            return wanted;
        for (int ring = 1; ring <= SearchSteps; ++ring)
        {
            for (int along = 1 - ring; along <= ring; ++along)
            {
                if (TryStep(level, wanted, bound, ring, along, out BlockPos found) ||
                    TryStep(level, wanted, bound, -ring, -along, out found) ||
                    TryStep(level, wanted, bound, -along, ring, out found) ||
                    TryStep(level, wanted, bound, along, -ring, out found))
                    return found;
            }
        }

        return wanted;
    }

    private static bool TryStep(Level level, BlockPos wanted, Player bound, int stepX, int stepZ,
        out BlockPos found)
    {
        found = wanted.Offset(stepX * Step, 0, stepZ * Step);
        return IsSafe(level, found, bound);
    }

    private static bool IsFree(Level level, LandmarkAtlas atlas, BlockPos pos, Player traveller)
    {
        if (traveller != null && BiomeLock.Find(level, pos, traveller) != null)
            return false;
        double x = pos.X;
        double z = pos.Z;
        level.ClampWithinLevelBounds(ref x, ref z, 0.0);
        return (int)x == pos.X && (int)z == pos.Z && !atlas.HasLandmark(pos.X >> 4, pos.Z >> 4);
    }
}

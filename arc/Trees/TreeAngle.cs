using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees;

internal static class TreeAngle
{
    internal const double Level = 0.5;

    internal static BlockPos Translate(BlockPos pos, double distance, double turn, double tilt)
    {
        double yaw = turn * 2.0 * Math.PI;
        double pitch = tilt * Math.PI;
        return pos.Offset(Round(Math.Sin(yaw) * Math.Sin(pitch) * distance), Round(Math.Cos(pitch) * distance),
            Round(Math.Cos(yaw) * Math.Sin(pitch) * distance));
    }

    private static int Round(double value) => (int)Math.Floor(value + 0.5);
}

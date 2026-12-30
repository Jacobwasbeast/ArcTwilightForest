using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal readonly record struct CornerOffsets((int X, int Z) AlongX, (int X, int Z) AlongZ, (int X, int Z) Inner)
{
    private static readonly CornerOffsets s_none = new((3, -3), (0, -3), (5, -9));
    private static readonly CornerOffsets s_clockwise = new((7, 0), (4, 3), (13, 5));
    private static readonly CornerOffsets s_half = new((1, 4), (1, 7), (-1, 13));
    private static readonly CornerOffsets s_counterclockwise = new((-3, 1), (-3, 1), (-9, -1));

    internal static CornerOffsets Of(Rotation rotation)
    {
        if (rotation == Rotation.Clockwise90)
            return s_clockwise;
        if (rotation == Rotation.Clockwise180)
            return s_half;
        return rotation == Rotation.Counterclockwise90 ? s_counterclockwise : s_none;
    }
}

using System;

namespace ArcTwilightForest.Landmarks.FallenTrunks;

internal readonly record struct TrunkProfile(int Radius)
{
    private const double SmallMiddle = 1.5;

    internal int Width => Radius == 1 ? 4 : Radius * 2 + 1;
    internal int SideLength => Radius == 1 ? 2 : Radius * 2 - 1;

    internal bool IsInside(int x, int y) =>
        Radius == 1 ? GetSmallDistance(x, y) <= 2.0 : GetDistance(x, y) <= Radius;

    internal bool IsBark(int x, int y)
    {
        if (Radius == 1)
            return GetSmallDistance(x, y) == 2.0;
        int distance = GetDistance(x, y);
        return distance <= Radius && distance > Radius / 2;
    }

    internal (int X, int Y) Unroll(int step)
    {
        int side = SideLength;
        int along = step % side + 1;
        return (step / side) switch
        {
            0 => (0, along),
            1 => (along, side + 1),
            2 => (side + 1, side + 1 - along),
            _ => (side + 1 - along, 0)
        };
    }

    private static double GetSmallDistance(int x, int y) => Math.Abs(x - SmallMiddle) + Math.Abs(y - SmallMiddle);

    private int GetDistance(int x, int y)
    {
        int alongX = Math.Abs(x - Radius);
        int alongY = Math.Abs(y - Radius);
        return Math.Max(alongX, alongY) + Math.Min(alongX, alongY) / 2;
    }
}

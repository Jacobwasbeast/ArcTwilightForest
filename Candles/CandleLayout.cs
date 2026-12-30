using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;

namespace ArcTwilightForest.Candles;

internal static class CandleLayout
{
    internal const int Most = 4;

    private static readonly Vector3d[][] s_flames =
    {
        Array.Empty<Vector3d>(),
        new Vector3d[] { new(0.5, 0.5, 0.5) },
        new Vector3d[] { new(0.375, 0.44, 0.5), new(0.625, 0.5, 0.44) },
        new Vector3d[] { new(0.5, 0.313, 0.625), new(0.375, 0.44, 0.5), new(0.56, 0.5, 0.44) },
        new Vector3d[]
        {
            new(0.44, 0.313, 0.56), new(0.625, 0.44, 0.56), new(0.375, 0.44, 0.375), new(0.56, 0.5, 0.375)
        }
    };

    private static readonly AABB[] s_boxes =
    {
        PixelBox.Make(7, 0, 7, 9, 6, 9),
        PixelBox.Make(7, 0, 7, 9, 6, 9),
        PixelBox.Make(5, 0, 6, 11, 6, 9),
        PixelBox.Make(5, 0, 6, 10, 6, 11),
        PixelBox.Make(5, 0, 5, 11, 6, 10)
    };

    internal static AABB GetBox(int count) => s_boxes[count];

    internal static Vector3d[] GetFlames(int count) => s_flames[count];

    internal static Vector3d[][] Shift(double x, double y, double z)
    {
        var shifted = new Vector3d[s_flames.Length][];
        for (int count = 0; count < shifted.Length; ++count)
            shifted[count] = Array.ConvertAll(s_flames[count], flame => flame + new Vector3d(x, y, z));
        return shifted;
    }
}

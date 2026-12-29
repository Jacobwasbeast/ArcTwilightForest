using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Shaping;

internal sealed class PyramidPit : TerrainShape
{
    private readonly int _span;
    private readonly int _padding;
    private readonly int _floor;
    private readonly BlockPos _center;

    internal PyramidPit(BoundingBox box, int padding) : base(GetArea(box, padding))
    {
        _span = Math.Max(box.GetXSpan(), box.GetZSpan());
        _padding = padding;
        _floor = box.Y0;
        _center = box.GetCenter();
    }

    internal override void Add(int x, int z, double[] density)
    {
        double distance = Math.Min(Math.Max(Math.Abs(x - _center.X - 0.5), Math.Abs(z - _center.Z - 0.5)), _span);
        int last = Math.Min(Area.Y1, density.Length - 1);
        for (int y = Math.Max(Area.Y0, 0); y <= last; ++y)
        {
            double floor = Slope(y, _floor - 1, _floor, 1.0, -1.0);
            double wall = distance - (_span >> 1) - _padding + Slope(y, _floor - 1, _floor + _span, 1.0, -1.0 - _span);
            density[y] += Math.Min(0.0, Math.Max(floor, wall));
        }
    }

    private static BoundingBox GetArea(BoundingBox box, int padding)
    {
        int span = Math.Max(box.GetXSpan(), box.GetZSpan());
        BlockPos center = box.GetCenter();
        int reach = span + padding;
        return new BoundingBox(center.X - reach, box.Y0, center.Z - reach, center.X + reach, box.Y0 + span,
            center.Z + reach);
    }
}

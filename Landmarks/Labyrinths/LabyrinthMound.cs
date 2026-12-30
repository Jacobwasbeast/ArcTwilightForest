using System;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class LabyrinthMound : TerrainShape
{
    private const double Radius = 35.0;
    private const double Steepness = 0.8;
    private const double MaskRadius = Radius * 0.7;
    private const double Farthest = 32.0;
    private const double GateWidth = 2.0;
    private const double Middle = 1.5;
    private const int Rise = 7;

    private readonly BlockPos _center;

    internal LabyrinthMound(BoundingBox box) : base(GetArea(box.GetCenter())) => _center = box.GetCenter();

    internal override void Add(int x, int z, double[] density)
    {
        double hillX = x - _center.X - 1.0;
        double hillZ = z - _center.Z - 2.0;
        double hill = Math.Sqrt(hillX * hillX + hillZ * hillZ);
        double alongX = Math.Abs(x - _center.X - Middle);
        double alongZ = Math.Abs(z - _center.Z - Middle);
        double far = Math.Min(Farthest, Math.Max(alongX, alongZ));
        double near = Math.Min(Farthest, Math.Min(alongX, alongZ));
        double maskX = x - _center.X - 0.5;
        double maskZ = z - _center.Z - 0.5;
        for (int y = Math.Max(Area.Y0, 0); y <= Math.Min(Area.Y1, density.Length - 1); ++y)
        {
            int rise = y - TerrainHeights.SeaLevel;
            double maskY = y - _center.Y - 0.5;
            double mask = Math.Clamp(
                Fade(Math.Sqrt(maskX * maskX + maskY * maskY + maskZ * maskZ), MaskRadius, Radius, 0.0), 0.0, 1.0);
            double gates = Math.Max(Slope(rise, 5, 6, -1.0, 1.0), near - GateWidth);
            double inside = Math.Clamp(Math.Max(gates, Slope(rise, -4, 3, 26.0, -1.0) - far), 0.0, 1.0);
            double mound = Math.Clamp(Hill(hill, y - _center.Y - Rise, Radius, Steepness), 0.0, 2.0);
            density[y] += Math.Min(mound, mask * inside);
        }
    }

    private static BoundingBox GetArea(BlockPos center)
    {
        const int reach = (int)MaskRadius + 1;
        return new BoundingBox(center.X - reach, center.Y - reach, center.Z - reach, center.X + reach,
            center.Y + reach, center.Z + reach);
    }
}

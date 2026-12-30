using System;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Lairs;

internal sealed class YetiVault : TerrainShape
{
    private const int Reach = 40;
    private const int Roof = 27;
    private const int Farthest = 64;
    private const int HallWidth = 20;
    private const double WallSoftness = 1.0 / 48.0;
    private const double Strength = 16.0;
    private const double FloorStrength = 32.0;
    private const double GateSlope = 15.0;

    private readonly BlockPos _center;

    internal YetiVault(BoundingBox box) : base(GetArea(box.GetCenter())) => _center = box.GetCenter();

    internal override void Add(int x, int z, double[] density)
    {
        int alongX = Math.Abs(x - _center.X);
        int alongZ = Math.Abs(z - _center.Z);
        int far = Math.Max(alongX, alongZ);
        int near = Math.Min(alongX, alongZ);
        int last = Math.Min(Area.Y1, density.Length - 1);
        for (int y = Area.Y0; y <= last; ++y)
        {
            int rise = y - TerrainHeights.SeaLevel;
            double outside = Math.Clamp((Slope(rise, 0, 29, 40.0, 32.0) - Math.Min(far, Reach)) * WallSoftness,
                0.0, 1.0);
            double floor = FloorStrength * Math.Max(Slope(rise, 15, 27, -1.0, 1.0), Slope(rise, -6, 6, 1.0, -1.0)) +
                           Math.Clamp(near, 1, Farthest);
            double walls = Slope(rise, 2, 26, -9.5, -2.5) +
                           Math.Min(Math.Min(near, Farthest), Math.Min(far, Farthest) - HallWidth);
            double gate = (GateSlope + Slope(rise, -8, 21, -46.0, -48.0) + Math.Min(far, Farthest)) / Farthest;
            density[y] += outside * Strength * Math.Max(Math.Max(floor, walls), gate);
        }
    }

    private static BoundingBox GetArea(BlockPos center) => new(center.X - Reach, 0, center.Z - Reach,
        center.X + Reach, TerrainHeights.SeaLevel + Roof - 1, center.Z + Reach);
}

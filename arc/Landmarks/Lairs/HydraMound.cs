using System;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Lairs;

internal sealed class HydraMound : HollowMound
{
    internal const int MouthOffset = 16;

    private const int Size = 2;
    private const int MoundRise = 8;
    private const double MouthRadius = 23.0;
    private const double DeepestCut = -2.0;

    internal HydraMound(BoundingBox box) : base(box, Size, MoundRise)
    {
    }

    protected override double GetFloor(double distance, int y) => GetFloor(y);

    protected override double GetExtra(double alongX, double alongZ, int y)
    {
        double x = alongX + MouthOffset;
        double z = alongZ + MouthOffset;
        double rise = y - Center.Y - 0.5;
        double cut = Fade(Math.Sqrt(x * x + z * z + rise * rise), MouthRadius, -MouthRadius, 0.0);
        return Math.Clamp(Math.Max(cut, GetFloor(y)), DeepestCut, 0.0);
    }

    private static double GetFloor(int y) => Slope(y, TerrainHeights.SeaLevel - 1, TerrainHeights.SeaLevel, 1.0, -4.0);
}

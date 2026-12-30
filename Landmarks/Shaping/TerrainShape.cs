using System;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Landmarks.Shaping;

internal abstract class TerrainShape
{
    protected TerrainShape(BoundingBox area) => Area = area;

    internal BoundingBox Area { get; }

    internal bool Covers(int x, int z) => x >= Area.X0 && x <= Area.X1 && z >= Area.Z0 && z <= Area.Z1;

    internal abstract void Add(int x, int z, double[] density);

    protected static double Slope(int y, double low, double high, double atLow, double atHigh) =>
        y <= low ? atLow : y >= high ? atHigh : atLow + (atHigh - atLow) * (y - low) / (high - low);

    protected static double Fade(double distance, double radius, double near, double far) =>
        distance >= radius ? far : near + (far - near) * distance / radius;

    protected static double Hill(double distance, double rise, double radius, double steepness)
    {
        if (distance >= Math.Abs(radius))
            return 0.0;
        double height = Math.Cos(distance / radius * Mth.PI) * radius / 3.0;
        return Math.Clamp(height * steepness - rise, -1.0, 1.0);
    }
}

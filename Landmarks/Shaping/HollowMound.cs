using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Shaping;

internal class HollowMound : TerrainShape
{
    private const double Strength = 8.0;
    private const double WallWidth = 8.0;
    private const int RoofRise = 6;

    private readonly double _radius;
    private readonly double _inner;
    private readonly double _mask;
    private readonly double _span;
    private readonly int _moundRise;

    internal HollowMound(BoundingBox box, int size, int moundRise) : base(GetArea(box))
    {
        _radius = (size * 4 + 0.8) * 8.0;
        _inner = _radius - WallWidth;
        _span = Math.Min(box.GetXSpan(), box.GetZSpan());
        _mask = _span * 0.5 + 5.0;
        _moundRise = moundRise;
        Foot = box.Y0;
        Center = box.GetCenter();
    }

    protected int Foot { get; }
    protected BlockPos Center { get; }
    protected double Inner => _inner;

    internal override void Add(int x, int z, double[] density)
    {
        double alongX = x - Center.X - 0.5;
        double alongZ = z - Center.Z - 0.5;
        double flat = alongX * alongX + alongZ * alongZ;
        double distance = Math.Sqrt(flat);
        int maskHeight = Center.Y - (int)Math.Ceiling(_radius * 0.1);
        int last = Math.Min(Area.Y1, density.Length - 1);
        for (int y = Math.Max(Area.Y0, 0); y <= last; ++y)
        {
            double rise = y - maskHeight - 0.5;
            double mask = Math.Clamp(Fade(Math.Sqrt(flat + rise * rise), _mask, _span * 0.25, 0.0), 0.0, 1.0);
            density[y] += Strength * (mask * GetHill(distance, flat, y) + GetExtra(alongX, alongZ, y));
        }
    }

    protected virtual double GetFloor(double distance, int y) => 0.0;

    protected virtual double GetExtra(double alongX, double alongZ, int y) => 0.0;

    private double GetHill(double distance, double flat, int y)
    {
        double mound = Math.Max(Hill(distance, y - Foot - _moundRise - 0.5, _radius, 0.7), 0.0);
        double roof = -Hill(distance, y - Foot - RoofRise - 0.5, _inner, 0.675);
        double rise = y - Foot - 0.5;
        double shell = Fade(Math.Sqrt(flat + rise * rise), _inner * 0.52, -_inner, 1.0);
        return Math.Min(mound, Math.Max(shell, Math.Max(roof, GetFloor(distance, y))));
    }

    private static BoundingBox GetArea(BoundingBox box)
    {
        BlockPos center = box.GetCenter();
        int reach = Math.Min(box.GetXSpan(), box.GetZSpan()) / 2 + 7;
        return new BoundingBox(center.X - reach, box.Y0 - reach, center.Z - reach, center.X + reach,
            box.Y1 + reach, center.Z + reach);
    }
}

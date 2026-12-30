using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FallenTrunks;

internal sealed class TrunkMound
{
    private const int Reach = 10;
    private const double Stretch = 1.3;

    private readonly BlockPos _center;
    private readonly bool _isAlongX;
    private readonly bool _isHighSide;
    private readonly double _radius;
    private readonly double _height;
    private readonly double _leanCos;
    private readonly double _leanSin;

    internal TrunkMound(BlockPos center, bool isAlongX, bool isHighSide, double radius, double height, double lean)
    {
        _center = center;
        _isAlongX = isAlongX;
        _isHighSide = isHighSide;
        _radius = radius;
        _height = height;
        _leanCos = Math.Cos(lean);
        _leanSin = Math.Sin(lean);
    }

    internal double FindTop(int x, int z)
    {
        double alongX = x - _center.X;
        double alongZ = z - _center.Z;
        double outward = (_isAlongX ? alongZ : alongX) * (_isHighSide ? 1.0 : -1.0);
        if (_isAlongX)
            alongZ *= Stretch;
        else
            alongX *= Stretch;
        double flat = alongX * alongX + alongZ * alongZ;
        if (outward < 0.0 || flat == 0.0 || flat > 9.0 * _radius * _radius)
            return double.NegativeInfinity;
        double distance = Math.Sqrt(flat);
        double doubleCos = (alongX * alongX - alongZ * alongZ) / flat;
        double doubleSin = 2.0 * alongX * alongZ / flat;
        distance /= 1.0 + (doubleSin * _leanCos - doubleCos * _leanSin) / 3.0;
        double height = Math.Tanh(2.0 - 2.0 * distance / _radius) -
                        distance * (1.0 - Math.Exp(-distance * _radius * 0.01));
        double top = _height * (height + 1.0);
        return top < -Reach ? double.NegativeInfinity : _center.Y + Math.Min(top, Reach);
    }
}

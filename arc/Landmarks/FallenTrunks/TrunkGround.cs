using System;
using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FallenTrunks;

internal sealed class TrunkGround : TerrainShape
{
    internal const int Reach = 10;

    private const int Rise = 20;
    private const double Softness = 0.7;

    private readonly BoundingBox _box;
    private readonly TrunkProfile _profile;
    private readonly TrunkMound[] _mounds;
    private readonly bool _isAlongX;
    private readonly int _ground;

    internal TrunkGround(FallenTrunk trunk) : base(new BoundingBox(trunk.Box.X0 - Reach, trunk.Box.Y0 - Reach,
        trunk.Box.Z0 - Reach, trunk.Box.X1 + Reach, trunk.Box.Y0 + Rise + 1, trunk.Box.Z1 + Reach))
    {
        _box = trunk.Box;
        _profile = trunk.Profile;
        _mounds = trunk.Mounds;
        _isAlongX = trunk.IsAlongX;
        _ground = trunk.Box.Y0 + (trunk.IsBig ? 1 : 0);
    }

    internal override void Add(int x, int z, double[] density)
    {
        double alongX = Math.Max(0, Math.Max(_box.X0 - x, x - _box.X1)) / (double)Reach;
        double alongZ = Math.Max(0, Math.Max(_box.Z0 - z, z - _box.Z1)) / (double)Reach;
        double distance = Math.Sqrt(alongX * alongX + alongZ * alongZ);
        double mound = double.NegativeInfinity;
        foreach (TrunkMound candidate in _mounds)
            mound = Math.Max(mound, candidate.FindTop(x, z));
        int across = _isAlongX ? z - _box.Z0 : x - _box.X0;
        int last = Math.Min(Area.Y1, density.Length - 1);
        for (int y = Math.Max(Area.Y0, 0); y <= last; ++y)
        {
            bool isInside = across >= 0 && across < _profile.Width && y >= _box.Y0 && y <= _box.Y1 &&
                            _profile.IsInside(across, y - _box.Y0);
            density[y] += y < mound && !isInside ? 1.0 : Flatten(distance, y - _ground);
        }
    }

    private static double Flatten(double distance, int rise)
    {
        if (rise is > Rise or < -Reach || distance >= 1.0)
            return 0.0;
        if (distance == 0.0 && rise > 0)
            return -1.0;
        double slope = rise < 0 ? distance * 0.5 + rise / 5.0 : rise;
        return -slope * (1.0 - distance) / Softness * Math.Exp(-distance / (1.0 - distance));
    }
}

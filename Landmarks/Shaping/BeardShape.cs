using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Shaping;

internal sealed class BeardShape : TerrainShape
{
    private const int Reach = 12;
    private const double Strength = 0.8;
    private const double Softness = 16.0;
    private const double BuryReach = 6.0;

    private readonly BoundingBox _box;
    private readonly BeardKind _kind;
    private readonly int _ground;

    internal BeardShape(BoundingBox box, BeardKind kind, int groundDelta, int highest = int.MaxValue)
        : base(new BoundingBox(box.X0 - Reach + 1, box.Y0 + groundDelta - Reach, box.Z0 - Reach + 1,
            box.X1 + Reach - 1, Math.Min(Math.Max(box.Y1, box.Y0 + groundDelta) + Reach, highest), box.Z1 + Reach - 1))
    {
        _box = box;
        _kind = kind;
        _ground = box.Y0 + groundDelta;
    }

    internal override void Add(int x, int z, double[] density)
    {
        int alongX = Math.Max(0, Math.Max(_box.X0 - x, x - _box.X1));
        int alongZ = Math.Max(0, Math.Max(_box.Z0 - z, z - _box.Z1));
        double flat = alongX * alongX + alongZ * alongZ;
        int last = Math.Min(Area.Y1, density.Length - 1);
        for (int y = Math.Max(Area.Y0, 0); y <= last; ++y)
        {
            int above = y - _ground;
            density[y] += _kind switch
            {
                BeardKind.Bury => Math.Max(1.0 - Math.Sqrt(flat + above * above * 0.25) / BuryReach, 0.0),
                BeardKind.Thin => GetBeard(flat, above, above),
                _ => GetBeard(flat, Math.Max(0, Math.Max(-above, y - _box.Y1)), above)
            };
        }
    }

    private static double GetBeard(double flat, int distance, int above)
    {
        if (distance is < -Reach or >= Reach)
            return 0.0;
        double middle = above + 0.5;
        double soft = distance + 0.5;
        double falloff = Math.Exp(-(flat + soft * soft) / Softness);
        return -middle / Math.Sqrt((flat + middle * middle) * 0.5) * 0.5 * falloff * Strength;
    }
}

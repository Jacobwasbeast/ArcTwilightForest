using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal sealed class HydraNeckline
{
    private const double SkullDrop = 0.5;
    private const double RaisedBack = 1.8;

    private static readonly Vector3d[] s_roots =
    {
        new(0.0, 3.0, -1.0), new(-1.0, 3.0, 3.0), new(1.0, 3.0, 3.0), new(-1.0, 2.5, 3.0), new(1.0, 2.5, 3.0),
        new(-1.0, 2.0, 5.0), new(1.0, 2.0, 5.0)
    };

    private static readonly float[] s_turns = { 0.0f, 90.0f, -90.0f, 135.0f, -135.0f, 135.0f, -135.0f };

    private readonly Hydra _hydra;
    private readonly int _head;

    internal HydraNeckline(Hydra hydra, int head)
    {
        _hydra = hydra;
        _head = head;
    }

    internal void Lay(HydraPart skull, HydraPart[] necks)
    {
        Vector3d start = GetRoot();
        Vector3d end = GetNape(skull);
        float startYaw = _hydra.YBodyRot;
        float endYaw = startYaw + Mth.WrapDegrees(skull.YRot - startYaw);
        float endPitch = Mth.WrapDegrees(skull.XRot);
        for (int i = 0; i < necks.Length; ++i)
        {
            float share = (float)i / (necks.Length - 1);
            Vector3d spot = end + (start - end) * share;
            necks[i].SetPos(spot.X, spot.Y, spot.Z);
            necks[i].Point(endYaw + (startYaw - endYaw) * share, endPitch - endPitch * share);
        }
    }

    private Vector3d GetRoot()
    {
        Vector3d root = s_roots[_head];
        float yaw = (_hydra.YBodyRot + s_turns[_head]) * Mth.DegToRad;
        float sin = Mth.Sin(yaw);
        float cos = Mth.Cos(yaw);
        return new Vector3d(_hydra.X + root.X * cos - root.Z * sin, _hydra.Y + root.Y,
            _hydra.Z + root.Z * cos + root.X * sin);
    }

    private static Vector3d GetNape(HydraPart skull)
    {
        var spot = new Vector3d(skull.X, skull.Y - SkullDrop, skull.Z);
        if (Mth.WrapDegrees(skull.XRot) > 0.0f)
        {
            float yaw = skull.YRot * Mth.DegToRad;
            return spot + new Vector3d(Mth.Sin(yaw) * RaisedBack, 0.0, -Mth.Cos(yaw) * RaisedBack);
        }

        Vec3 look = skull.GetLookAngle();
        return spot - new Vector3d(look.X, look.Y, look.Z);
    }
}

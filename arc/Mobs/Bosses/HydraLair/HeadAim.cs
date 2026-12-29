using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal sealed class HeadAim
{
    private const double Brow = 1.0;
    private const float IdleTurn = 1.5f;
    private const float IdleReach = 30.0f;
    private const double IdleHeight = 3.0;

    private readonly Hydra _hydra;
    private readonly HydraFlesh _skull;
    private Vector3d _spot;

    internal HeadAim(Hydra hydra, HydraFlesh skull)
    {
        _hydra = hydra;
        _skull = skull;
    }

    internal Vector3d Direction
    {
        get
        {
            Vec3 look = _skull.GetLookAngle();
            return new Vector3d(look.X, look.Y, look.Z);
        }
    }

    internal Vector3d Mouth => new Vector3d(_skull.X, _skull.Y + Brow, _skull.Z);

    internal void Face(Entity target, float turn)
    {
        FacePoint(new Vector3d(target.X, target.Y + target.GetEyeHeight(), target.Z), turn);
        _spot = new Vector3d(target.X, target.Y, target.Z);
    }

    internal void FaceSpot(float turn) => FacePoint(_spot, turn);

    internal void FaceAhead()
    {
        float yaw = _hydra.YRot * Mth.DegToRad;
        FacePoint(
            new Vector3d(_hydra.X - Mth.Sin(yaw) * IdleReach, _hydra.Y + IdleHeight,
                _hydra.Z + Mth.Cos(yaw) * IdleReach), IdleTurn);
    }

    internal void LimitTurn(float lowest, float highest) =>
        _skull.YRot = _hydra.YBodyRot +
                      Math.Clamp(Mth.WrapDegrees(_skull.YRot - _hydra.YBodyRot), lowest, highest);

    internal void MarkAhead(double distance) => _spot = Mouth + Direction * distance;

    internal void MoveSpotTowards(Entity target, double distance) =>
        _spot += (new Vector3d(target.X, target.Y, target.Z) - _spot).Normalize() * distance;

    private void FacePoint(Vector3d point, float turn)
    {
        Vector3d way = point - Mouth;
        float yaw = (float)Math.Atan2(way.Z, way.X) * Mth.RadToDeg - 90.0f;
        _skull.XRot = -(float)Math.Atan2(way.Y, Math.Sqrt(way.X * way.X + way.Z * way.Z)) * Mth.RadToDeg;
        _skull.YRot = Mth.WrapDegrees(_skull.YRot + Math.Clamp(Mth.WrapDegrees(yaw - _skull.YRot), -turn, turn));
    }
}

using ArcTwilightForest.Geometry;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

internal sealed class GhastFlightGoal : Goal
{
    private const double Arrived = 1.0;
    private const double Lost = 3600.0;

    private readonly CarminiteGhastguard _ghast;

    internal GhastFlightGoal(CarminiteGhastguard ghast)
    {
        _ghast = ghast;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "GhastFlight";

    public override bool CanUse()
    {
        MoveControl control = _ghast.GetMoveControl();
        return (!control.HasWanted() || _ghast.DistanceToSqr(control.WantedX, control.WantedY, control.WantedZ) is
                   < Arrived or > Lost) &&
               (_ghast.GetTarget() == null || !_ghast.Home.Contains(_ghast));
    }

    public override bool CanContinueToUse() => false;

    public override void Start()
    {
        float range = _ghast.WanderRange;
        var spot = new Vector3d(_ghast.X, _ghast.Y, _ghast.Z);
        if (!_ghast.Home.Contains(_ghast) && _ghast.Home.Center is { } center)
        {
            var path = new Vector3d(center.X - spot.X, center.Y - spot.Y, center.Z - spot.Z);
            double distance = path.Length;
            if (distance <= range)
            {
                Fly(center.X, center.Y, center.Z);
                return;
            }

            spot += path * (range / distance);
        }

        Fly(spot.X + Scatter(range), spot.Y + Scatter(range), spot.Z + Scatter(range));
    }

    private void Fly(double x, double y, double z) => _ghast.GetMoveControl().SetWantedPosition(x, y, z, 1.0);

    private double Scatter(float range) => (_ghast.GetRandom().NextFloat() * 2.0f - 1.0f) * range;
}

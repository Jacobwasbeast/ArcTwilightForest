using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Goals.Flight;

internal sealed class FaceFlightGoal : Goal
{
    private const double Sight = 4096.0;

    private readonly Mob _mob;

    internal FaceFlightGoal(Mob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(2);
    }

    public override string GetName() => "FaceFlight";

    public override bool CanUse() => true;

    public override void Tick()
    {
        LivingEntity target = _mob.GetTarget();
        if (target == null)
            Face(_mob.Xd, _mob.Zd);
        else if (_mob.DistanceToSqr(target) < Sight)
            Face(target.X - _mob.X, target.Z - _mob.Z);
    }

    private void Face(double x, double z)
    {
        _mob.YRot = -(float)Math.Atan2(x, z) * Mth.RadToDeg;
        _mob.YBodyRot = _mob.YRot;
    }
}

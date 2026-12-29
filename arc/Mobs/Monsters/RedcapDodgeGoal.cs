using System;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters;

internal sealed class RedcapDodgeGoal : RedcapGoal
{
    private const double Nearest = 9.0;
    private const double Farthest = 36.0;
    private const double Radius = 5.0;
    private const float HeadTurn = 30.0f;

    private readonly float _step;
    private LivingEntity _target;

    internal RedcapDodgeGoal(Redcap redcap) : base(redcap)
    {
        _step = redcap.GetRandom().NextBoolean() ? 1.0f : -1.0f;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "RedcapDodge";

    public override bool CanUse()
    {
        _target = Redcap.GetTarget();
        return IsBeingWatched();
    }

    public override void Start()
    {
        float angle = (float)Math.Atan2(Redcap.Z - _target.Z, Redcap.X - _target.X) + _step;
        Redcap.GetNavigation().MoveTo(_target.X + Mth.Cos(angle) * Radius, Redcap.BoundingBox.MinY,
            _target.Z + Mth.Sin(angle) * Radius, 1.0);
    }

    public override bool CanContinueToUse()
    {
        return Redcap.GetTarget() != null && _target.IsAlive() && !Redcap.GetNavigation().IsDone() &&
               IsBeingWatched();
    }

    public override void Tick() => Redcap.GetLookControl().SetLookAt(_target, HeadTurn, HeadTurn);

    public override void Stop()
    {
        _target = null;
        Redcap.GetNavigation().Stop();
    }

    private bool IsBeingWatched()
    {
        return _target != null && Redcap.IsShy &&
               Redcap.DistanceToSqr(_target) is >= Nearest and <= Farthest && IsWatchedBy(_target);
    }
}

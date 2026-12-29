using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class AvoidDangerGoal : Goal
{
    private const double HeightRange = 3.0;
    private const int FleeRange = 16;
    private const int FleeHeight = 7;
    private const double Close = 49.0;

    private readonly PathfinderMob _mob;
    private readonly System.Type _danger;
    private readonly double _distance;
    private readonly double _farSpeed;
    private readonly double _nearSpeed;
    private Entity _avoided;
    private Path _path;

    internal AvoidDangerGoal(PathfinderMob mob, System.Type danger, double distance, double farSpeed,
        double nearSpeed)
    {
        _mob = mob;
        _danger = danger;
        _distance = distance;
        _farSpeed = farSpeed;
        _nearSpeed = nearSpeed;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "AvoidDanger";

    public override bool CanUse()
    {
        _avoided = _mob.Level.GetEntitiesOfClass(_danger, _mob.BoundingBox.Grow(_distance, HeightRange, _distance))
            .Find(entity => entity.IsAlive() && _mob.GetSensing().CanSee(entity));
        if (_avoided == null)
            return false;
        Vec3 refuge = RandomPos.GetPosAvoid(_mob, FleeRange, FleeHeight,
            Vec3.NewTemp(_avoided.X, _avoided.Y, _avoided.Z));
        if (refuge == null || _avoided.DistanceToSqr(refuge.X, refuge.Y, refuge.Z) < _avoided.DistanceToSqr(_mob))
            return false;
        _path = _mob.GetNavigation().CreatePath(refuge.X, refuge.Y, refuge.Z, 0);
        return _path != null;
    }

    public override bool CanContinueToUse() => !_mob.GetNavigation().IsDone();

    public override void Start() => _mob.GetNavigation().MoveTo(_path, _farSpeed);

    public override void Stop() => _avoided = null;

    public override void Tick() =>
        _mob.GetNavigation().SetSpeedModifier(_mob.DistanceToSqr(_avoided) < Close ? _nearSpeed : _farSpeed);
}

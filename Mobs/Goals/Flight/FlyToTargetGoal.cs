using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals.Flight;

internal sealed class FlyToTargetGoal : Goal
{
    private const double Speed = 0.5;

    private readonly Mob _mob;

    internal FlyToTargetGoal(Mob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "FlyToTarget";

    public override bool CanUse() => _mob.GetTarget() != null;

    public override bool CanContinueToUse() => false;

    public override void Start()
    {
        if (_mob.GetTarget() is { } target)
            _mob.GetMoveControl().SetWantedPosition(target.X, target.Y, target.Z, Speed);
    }
}

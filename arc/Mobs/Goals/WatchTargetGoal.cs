using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class WatchTargetGoal : Goal
{
    private const float HeadTurn = 100.0f;

    private readonly Mob _mob;

    internal WatchTargetGoal(Mob mob) => _mob = mob;

    public override string GetName() => "WatchTarget";

    public override bool CanUse() => _mob.GetTarget() != null;

    public override void Tick()
    {
        if (_mob.GetTarget() is { } target)
            _mob.GetLookControl().SetLookAt(target, HeadTurn, HeadTurn);
    }
}

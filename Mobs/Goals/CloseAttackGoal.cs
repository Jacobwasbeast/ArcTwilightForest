using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class CloseAttackGoal : Goal
{
    private const int Interval = 20;

    private readonly Mob _mob;
    private int _cooldown;

    internal CloseAttackGoal(Mob mob) => _mob = mob;

    public override string GetName() => "CloseAttack";

    public override bool CanUse() => _mob.GetTarget() is { } target && MobStrike.IsInReach(_mob, target);

    public override void Start() => _cooldown = 0;

    public override void Tick()
    {
        if (_cooldown > 0)
        {
            --_cooldown;
            return;
        }

        if (_mob.GetTarget() is not { } target || !MobStrike.IsInReach(_mob, target) || !_mob.CanSee(target))
            return;
        _cooldown = Interval;
        _mob.Swing(InteractionHand.MainHand);
        _mob.DoHurtTarget(target);
    }
}

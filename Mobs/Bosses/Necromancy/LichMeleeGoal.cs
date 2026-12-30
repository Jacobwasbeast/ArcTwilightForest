using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichMeleeGoal : MeleeAttackGoal
{
    private const double Speed = 0.75;

    private readonly Lich _lich;

    internal LichMeleeGoal(Lich lich) : base(lich, Speed, true) => _lich = lich;

    public override bool CanUse() => _lich.Phase == LichPhase.Melee && base.CanUse();

    public override void Start()
    {
        base.Start();
        _lich.Hold(GameItems.GoldenSword);
    }

    public override void Tick()
    {
        if (_lich.IsVanished)
            return;
        base.Tick();
        LivingEntity target = _lich.GetTarget();
        if (_lich.GetNavigation().IsDone() && _lich.DistanceToSqr(target) > GetAttackReachSqr(target) &&
            !_lich.GetNavigation().MoveTo(target, Speed))
            _lich.Leap.ToSightOf(target);
    }
}

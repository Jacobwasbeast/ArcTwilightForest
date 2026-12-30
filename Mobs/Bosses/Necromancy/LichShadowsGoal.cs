using ArcTwilightForest.Scepters;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichShadowsGoal : Goal
{
    private const double Range = 30.0;
    private const int WakeTicks = 20;
    private const int LeapRest = 60;
    private const int ShotRest = 100;

    private readonly Lich _lich;

    internal LichShadowsGoal(Lich lich)
    {
        _lich = lich;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "LichShadows";

    public override bool CanUse() =>
        !_lich.IsShadow && _lich.Phase == LichPhase.Shadows && _lich.TickCount > WakeTicks &&
        _lich.GetTarget() != null;

    public override void Start() => _lich.Hold(TwilightScepters.TwilightScepter);

    public override void Stop() => _lich.Shadows.Dismiss();

    public override void Tick()
    {
        foreach (Lich shadow in _lich.Shadows.All)
        {
            shadow.AttackRest = _lich.AttackRest;
            shadow.VanishAlong(_lich);
        }

        if (_lich.IsVanished)
            return;
        if (_lich.AttackRest == LeapRest)
        {
            if (_lich.Leap.ToNewTarget(Range))
                _lich.Shadows.TryCast(_lich.GetTarget());
            else
                _lich.Leap.Home();
        }
        else if (_lich.AttackRest == 0 && _lich.GetTarget() is { } target &&
                 _lich.DistanceToSqr(target) < Range * Range)
        {
            Shoot(_lich);
            foreach (Lich shadow in _lich.Shadows.All)
            {
                shadow.SetTarget(target);
                Shoot(shadow);
            }
        }
    }

    private static void Shoot(Lich lich)
    {
        lich.Shoot();
        lich.IsBombNext = lich.GetRandom().NextInt(3) == 0;
        lich.AttackRest = ShotRest;
    }
}

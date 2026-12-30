using ArcTwilightForest.Scepters;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal sealed class LichMinionsGoal : Goal
{
    private const float Range = 20.0f;
    private const float FarRange = Range * 0.75f;
    private const float NearRange = Range * 0.25f;
    private const float StrikeRange = 2.0f;
    private const int SummonRate = 15;
    private const int SeenTicks = 40;
    private const int StrafeTicks = 40;
    private const float TurnOdds = 0.3f;
    private const float StrafeSpeed = 0.5f;
    private const float Turn = 30.0f;
    private const int ShortRest = 20;
    private const int ShotRest = 60;

    private readonly Lich _lich;
    private int _seenTicks;
    private int _strafeTicks = -1;
    private bool _isClockwise;
    private bool _isBackwards;

    internal LichMinionsGoal(Lich lich)
    {
        _lich = lich;
        SetRequiredControlFlags(1 | 2);
    }

    public override string GetName() => "LichMinions";

    public override bool CanUse() => !_lich.IsShadow && _lich.Phase == LichPhase.Minions;

    public override void Start() => _lich.Hold(TwilightScepters.ZombieScepter);

    public override void Stop() => _seenTicks = 0;

    public override void Tick()
    {
        if (_lich.IsVanished || _lich.GetTarget() is not { } target)
            return;
        float distance = _lich.DistanceTo(target);
        if (_lich.AttackRest % SummonRate == 0)
            _lich.Servants.Summon();
        bool isSeen = _lich.GetSensing().CanSee(target);
        if (isSeen != _seenTicks > 0)
            _seenTicks = 0;
        _seenTicks += isSeen ? 1 : -1;
        Strafe(target, distance);
        if (_lich.AttackRest == 0)
            Fight(target, distance, isSeen);
    }

    private void Strafe(LivingEntity target, float distance)
    {
        if (distance >= Range || _seenTicks < SeenTicks)
        {
            _strafeTicks = -1;
            _lich.GetLookControl().SetLookAt(target, Turn, Turn);
            return;
        }

        _lich.GetNavigation().Stop();
        if (++_strafeTicks >= StrafeTicks)
        {
            _isClockwise ^= _lich.GetRandom().NextFloat() < TurnOdds;
            _isBackwards ^= _lich.GetRandom().NextFloat() < TurnOdds;
            _strafeTicks = 0;
        }

        if (distance > FarRange)
            _isBackwards = false;
        else if (distance < NearRange)
            _isBackwards = true;
        _lich.MoveControl.Strafe(_isBackwards ? -StrafeSpeed : StrafeSpeed, _isClockwise ? StrafeSpeed : -StrafeSpeed);
        _lich.LookAt(target, Turn, Turn);
    }

    private void Fight(LivingEntity target, float distance, bool isSeen)
    {
        if (distance < StrikeRange)
        {
            _lich.DoHurtTarget(target);
            _lich.Swing(InteractionHand.MainHand);
            _lich.AttackRest = ShortRest;
        }
        else if (distance < Range && isSeen)
        {
            _lich.Shoot();
            _lich.IsBombNext = !_lich.GetRandom().NextBoolean();
            _lich.AttackRest = ShotRest;
        }
        else
        {
            _lich.Leap.ToNewTarget(Range);
            _lich.AttackRest = ShortRest;
        }
    }
}

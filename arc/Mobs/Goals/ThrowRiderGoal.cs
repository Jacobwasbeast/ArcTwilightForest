using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class ThrowRiderGoal : MeleeAttackGoal
{
    private const int ShortestHold = 10;
    private const int HoldSpread = 30;
    private const int ShortestChase = 80;
    private const int ChaseSpread = 40;
    private const int Pause = 3;
    private const float LowPitch = 1.25f;
    private const float PitchSpread = 0.5f;

    private readonly SoundEvent _grab;
    private readonly SoundEvent _throw;
    private int _hold;
    private int _chase;
    private int _pause;

    internal ThrowRiderGoal(PathfinderMob mob, double speed, SoundEvent grab, SoundEvent @throw) :
        base(mob, speed, false)
    {
        _grab = grab;
        _throw = @throw;
    }

    private bool IsHolding => Mob.GetPassengers().Count > 0;

    public override string GetName() => "ThrowRider";

    public override bool CanUse()
    {
        return !IsHolding && Mob.GetTarget() is { } target && !MobTag.Bosses.Contains(target) &&
               Flinging.IsReady(target) && base.CanUse();
    }

    public override void Start()
    {
        _hold = ShortestHold + Mob.GetRandom().NextInt(HoldSpread);
        _chase = ShortestChase + Mob.GetRandom().NextInt(ChaseSpread);
        base.Start();
    }

    public override bool CanContinueToUse() =>
        IsHolding ? _hold > 0 : _chase > 0 && base.CanContinueToUse();

    public override void Tick()
    {
        --_chase;
        if (IsHolding)
            --_hold;
        else
            base.Tick();
    }

    public override void CheckAndPerformAttack(LivingEntity target, double distance)
    {
        if (!MobStrike.IsInReach(Mob, target) || TicksUntilNextAttack > 0 || IsHolding || --_pause > 0)
            return;
        _pause = Pause;
        TicksUntilNextAttack = AttackInterval;
        Mob.Swing(InteractionHand.MainHand);
        if (HostileGrip.Snatch(Mob, target))
            Play(_grab);
    }

    public override void Stop()
    {
        if (HostileGrip.GetVictim(Mob) is { } victim)
        {
            Play(_throw);
            Flinging.Launch(Mob, victim);
        }

        base.Stop();
    }

    private void Play(SoundEvent sound) =>
        Mob.PlaySound(sound, 1.0f, LowPitch + Mob.GetRandom().NextFloat() * PitchSpread);
}

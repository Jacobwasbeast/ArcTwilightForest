using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class BreathGoal<T> : Goal where T : Mob, IBreather
{
    private const int WarmUp = 5;
    private const double AimHeight = 0.25;
    private const double AimRange = 30.0;
    private const double AimOffset = 3.0;
    private const double AimSpread = 0.5;
    private const float TurnSpeed = 100.0f;
    private const float QuarterTurn = 90.0f;
    private const float HeadTurn = 10.0f;

    private readonly T _mob;
    private readonly float _range;
    private readonly int _duration;
    private readonly float _chance;
    private LivingEntity _target;
    private Vec3 _aim;
    private int _timeLeft;

    internal BreathGoal(T mob, float range, int duration, float chance)
    {
        _mob = mob;
        _range = range;
        _duration = duration;
        _chance = chance;
        SetRequiredControlFlags(1 | 2 | 4);
    }

    public override string GetName() => "Breath";

    public override bool CanUse()
    {
        _target = _mob.GetLastHurtByMob();
        if (_target == null || !CanReach(_target) || _mob.GetRandom().NextFloat() >= _chance)
            return false;
        _aim = Vec3.NewPermanent(_target.X, _target.Y + _target.GetEyeHeight(), _target.Z);
        return true;
    }

    public override void Start()
    {
        _timeLeft = _duration;
        _mob.IsBreathing = true;
    }

    public override bool CanContinueToUse() => _timeLeft > 0 && _mob.IsAlive() && CanReach(_target);

    public override void Tick()
    {
        --_timeLeft;
        _mob.GetLookControl().SetLookAt(_aim.X, _aim.Y, _aim.Z, HeadTurn, _mob.GetMaxHeadXRot());
        FaceAim();
        if (_duration - _timeLeft > WarmUp && FindInSight() is { } victim)
            _mob.BreatheOn(victim);
    }

    public override void Stop()
    {
        _timeLeft = 0;
        _target = null;
        _mob.IsBreathing = false;
    }

    private static bool IsPrey(Entity entity)
    {
        return entity is LivingEntity && entity.IsAlive() &&
               !(entity is Player player && (player.Abilities.Instabuild || player.IsSpectator()));
    }

    private bool CanReach(LivingEntity target) =>
        IsPrey(target) && _mob.DistanceToSqr(target) <= _range * _range && _mob.GetSensing().CanSee(target);

    private Entity FindInSight()
    {
        Vec3 look = _mob.GetViewVector(1.0f);
        Vec3 from = Vec3.NewTemp(_mob.X, _mob.Y + AimHeight, _mob.Z);
        Vec3 to = Vec3.NewTemp(_mob.X + look.X * AimRange, _mob.Y + AimHeight + look.Y * AimRange,
            _mob.Z + look.Z * AimRange);
        AABB sight = _mob.BoundingBox.Move(look.X * AimOffset, look.Y * AimOffset, look.Z * AimOffset)
            .Grow(AimSpread);
        Entity nearest = null;
        double shortest = double.MaxValue;
        foreach (Entity entity in _mob.Level.GetEntities(_mob, sight, null))
        {
            if (!entity.IsPickable() || !IsPrey(entity))
                continue;
            AABB box = entity.BoundingBox.Grow(entity.GetPickRadius());
            double distance = box.Contains(from) ? 0.0 : box.Clip(from, to)?.Location.DistanceToSqr(from) ??
                                                         double.MaxValue;
            if (distance >= shortest)
                continue;
            nearest = entity;
            shortest = distance;
        }

        return nearest;
    }

    private void FaceAim()
    {
        double x = _aim.X - _mob.X;
        double y = _mob.Y + AimHeight - _aim.Y;
        double z = _aim.Z - _mob.Z;
        float pitch = (float)Math.Atan2(y, Math.Sqrt(x * x + z * z)) * Mth.RadToDeg;
        float yaw = (float)Math.Atan2(z, x) * Mth.RadToDeg - QuarterTurn;
        _mob.XRot = Turn(_mob.XRot, pitch);
        _mob.YRot = Turn(_mob.YRot, yaw);
    }

    private static float Turn(float current, float wanted) =>
        current + Mth.Clamp(Mth.WrapDegrees(wanted - current), -TurnSpeed, TurnSpeed);
}

using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Projectiles;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

internal sealed class StareGoal : Goal
{
    private const double Range = 64.0;
    private const float Turn = 10.0f;
    private const int WarnTick = 10;
    private const int RestTicks = 40;
    private const int ForgetChance = 6;
    private const float WarnVolume = 10.0f;
    private const double Muzzle = 4.0;

    private readonly CarminiteGhastguard _ghast;
    private int _timer;

    internal StareGoal(CarminiteGhastguard ghast) => _ghast = ghast;

    public override string GetName() => "Stare";

    public override bool CanUse() => _ghast.GetTarget() != null && _ghast.CanAttack(_ghast.GetTarget());

    public override bool CanContinueToUse() => _ghast.GetTarget() != null;

    public override void Start() => _timer = 0;

    public override void Stop()
    {
        _timer = 0;
        Show();
    }

    public override void Tick()
    {
        LivingEntity target = _ghast.GetTarget();
        if (target.DistanceToSqr(_ghast) < Range * Range && _ghast.CanSee(target) && _ghast.CanAttack(target))
        {
            _ghast.GetLookControl().SetLookAt(target, Turn, _ghast.GetMaxHeadXRot());
            Wind(target);
        }
        else if (_timer > 0)
            --_timer;

        Show();
    }

    private void Wind(LivingEntity target)
    {
        ++_timer;
        if (_timer == WarnTick)
            _ghast.PlaySound(_ghast.WarnSound, WarnVolume, _ghast.GetVoicePitch());
        if (_timer < CarminiteGhastguard.FullCharge)
            return;
        Spit(target);
        _timer = -RestTicks;
        if (_ghast.GetRandom().NextInt(ForgetChance) == 0)
            _ghast.SetTarget(null);
    }

    private void Spit(LivingEntity target)
    {
        Vec3 look = _ghast.GetViewVector(1.0f);
        double x = _ghast.X + look.X * Muzzle;
        double y = _ghast.Y + _ghast.BbHeight * 0.5 + 0.5;
        double z = _ghast.Z + look.Z * Muzzle;
        _ghast.PlaySound(_ghast.ShootSound, WarnVolume, _ghast.GetVoicePitch());
        var fireball = new LargeFireball(_ghast.Level, _ghast, target.X - x,
            target.Y + target.BbHeight * 0.5 - y, target.Z - z)
        {
            ExplosionPower = _ghast.GetExplosionPower(),
            X = x,
            Y = y,
            Z = z
        };
        _ghast.Level.AddEntity(fireball);
    }

    private void Show()
    {
        _ghast.SetCharging(_timer > WarnTick);
        _ghast.ShowWinding(_timer > 0);
    }
}

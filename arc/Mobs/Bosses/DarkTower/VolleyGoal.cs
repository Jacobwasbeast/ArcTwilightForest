using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

internal sealed class VolleyGoal : Goal
{
    private const double Range = 4096.0;
    private const float TurnSpeed = 10.0f;
    private const float Volume = 10.0f;
    private const int Warning = 10;
    private const int Release = 20;
    private const int Rest = -40;
    private const double Muzzle = 8.5;
    private const double FirstLift = 2.0;
    private const float Spread = 8.0f;

    private readonly UrGhast _ghast;
    private bool _isWaiting;

    internal VolleyGoal(UrGhast ghast) => _ghast = ghast;

    internal int Charge { get; private set; }
    internal bool IsAiming => Charge > Warning;

    public override string GetName() => "Volley";

    public override bool CanUse() => _ghast.GetTarget() != null && !_ghast.IsInTantrum;

    public override void Start() => Charge = 0;

    public override void Tick()
    {
        _isWaiting = !_isWaiting;
        if (_isWaiting)
            return;
        LivingEntity target = _ghast.GetTarget();
        if (_ghast.DistanceToSqr(target) >= Range || !_ghast.GetSensing().CanSee(target))
        {
            Charge -= Math.Sign(Math.Max(0, Charge));
            return;
        }

        ++Charge;
        _ghast.GetLookControl().SetLookAt(target, TurnSpeed, _ghast.GetMaxHeadXRot());
        if (Charge == Warning)
            _ghast.PlaySound(TwilightGhast.Warn, Volume, _ghast.GetVoicePitch());
        if (Charge < Release)
            return;
        _ghast.PlaySound(TwilightGhast.Shoot, Volume, _ghast.GetVoicePitch());
        Fire(target);
        Charge = Rest;
    }

    private void Fire(LivingEntity target)
    {
        double x = target.X - _ghast.X;
        double y = target.BoundingBox.MinY + target.BbHeight / 2.0 - (_ghast.Y + _ghast.BbHeight / 2.0);
        double z = target.Z - _ghast.Z;
        Fire(x, y, z, FirstLift);
        Fire(x + Stray(), y, z + Stray(), 0.0);
        Fire(x + Stray(), y, z + Stray(), 0.0);
    }

    private void Fire(double x, double y, double z, double lift)
    {
        Vec3 look = _ghast.GetViewVector(1.0f);
        var fireball = new GhastFireball(_ghast.Level, _ghast, x, y, z);
        fireball.SetPos(_ghast.X + look.X * Muzzle, _ghast.Y + _ghast.BbHeight / 2.0 + look.Y * Muzzle + lift,
            _ghast.Z + look.Z * Muzzle);
        _ghast.Level.AddEntity(fireball);
    }

    private float Stray() => (_ghast.GetRandom().NextFloat() - _ghast.GetRandom().NextFloat()) * Spread;
}

using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Snake;

public sealed class NagaSegment : MultiEntityMobPart
{
    private const float Size = 2.0f;
    private const float Damage = 2.0f;
    private const float AnimalDamage = 6.0f;
    private const float GrowSpread = 0.1f;
    private const float DeathVolume = 0.25f;

    private readonly Naga _naga;
    private readonly List<Entity> _touched = new();
    private int _countdown;

    internal NagaSegment(Naga naga) : base(naga, "segment", 0.0f, 0.0f)
    {
        _naga = naga;
        SetPos(naga.X, naga.Y, naga.Z);
    }

    internal bool IsActive { get; private set; }

    public override bool IsPickable() => IsActive;

    internal void Grow(int index)
    {
        IsActive = true;
        _countdown = 0;
        SetSize(Size, Size);
        MoveTo(_naga.X + GrowSpread * index, _naga.Y + 0.5, _naga.Z + GrowSpread * index,
            Random.NextFloat() * 360.0f, 0.0f);
        _naga.Puff(X, Y, Z, ParticleType.ParticleLargeExplode);
    }

    internal void Wither(int ticks) => _countdown = ticks;

    internal void Advance()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        YRotO = YRot;
        XRotO = XRot;
        ++TickCount;
        if (!IsActive)
            return;
        Shove();
        if (_countdown > 0 && --_countdown == 0)
            Burst();
    }

    internal void Turn(double x, double y, double z, float yaw, float pitch)
    {
        SetPos(x, y, z);
        YRotO = yaw - Mth.WrapDegrees(yaw - YRotO);
        YRot = yaw;
        XRot = pitch;
    }

    private void Burst()
    {
        IsActive = false;
        _naga.Puff(X, Y, Z, ParticleType.ParticleLargeExplode);
        _naga.PlaySound(_naga.Kind.Voice.Hurt, DeathVolume,
            _naga.GetVoicePitch() * 0.75f + 0.5f * Random.NextFloat());
        _naga.DeathTime = 0;
        SetSize(0.0f, 0.0f);
    }

    private void Shove()
    {
        Level.GetEntities(this, BoundingBox, null, _touched);
        foreach (Entity entity in _touched)
        {
            if (!entity.IsPushable(this))
                continue;
            entity.Push(this);
            if (!Level.IsClientSide && entity is LivingEntity and not Naga && !_naga.IsDazed && _naga.IsAlive())
                entity.Hurt(DamageSource.CreateMobAttack(_naga), entity is Animal ? AnimalDamage : Damage);
        }
    }
}

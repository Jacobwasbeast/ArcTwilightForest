using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Scepters;

public sealed class TwilightBolt : ReturnableBolt
{
    private const float Weight = 0.003f;
    private const float Power = 6.0f;

    public TwilightBolt(Level level) : base(level)
    {
    }

    internal TwilightBolt(Level level, LivingEntity owner) : base(level, owner) =>
        ShootFromRotation(owner, owner.XRot, owner.YRot, 0.0f, ReturnSpeed, 1.0f);

    public override ulong GetType() => TwilightScepters.BoltType.GetGameType();

    public override float GetGravity() => Weight;

    protected override void HitEntity(Entity target)
    {
        if (Level.IsClientSide)
            return;
        if (target is LivingEntity)
            target.Hurt(ForestStrike.Twilight(this, GetOwner()), Power);
        Level.PlaySound(null, target.X, target.Y, target.Z, TwilightSounds.TwilightHit,
            GetOwner()?.GetSoundSource() ?? SoundSource.Players, 1.0f, 1.0f, TwilightSounds.Range);
        Burst();
    }

    protected override void ShowBurst() => Crumble(TwilightScepters.Orb, Array.Empty<int>());
}

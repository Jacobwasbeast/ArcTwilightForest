using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

public sealed class HydraMortar : ForestProjectile
{
    internal const float Width = 0.75f;
    private const int FuseTicks = 80;
    private const int DeflectFuse = 20;
    private const float DeflectSpeed = 1.5f;
    private const float DeflectSpread = 0.1f;
    private const float Fall = 0.05f;
    private const float LaunchTilt = -20.0f;
    private const float LaunchSpeed = 0.5f;
    private const float SmallBlast = 0.1f;
    private const float LargeBlast = 4.0f;
    private const float WeakestWall = 0.8f;
    private const float Damage = 18.0f;
    private const int BurnSeconds = 5;

    private static readonly Tag<Block> s_protected =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":common_protections"));

    private readonly bool _isBlasting;
    private bool _hasLanded;

    public HydraMortar(Level level) : base(level) => SetSize(Width, Width);

    internal HydraMortar(Hydra hydra, HydraHead head, bool isBlasting) : base(hydra.Level, hydra)
    {
        _isBlasting = isBlasting;
        SetSize(Width, Width);
        Vector3d lips = HeadSparks.GetLips(head);
        MoveTo(lips.X, lips.Y, lips.Z, 0.0f, 0.0f);
        ShootFromRotation(this, head.Skull.XRot, head.Skull.YRot, LaunchTilt, LaunchSpeed, 1.0f);
    }

    internal int Fuse { get; private set; } = FuseTicks;

    protected override bool CanBeParried => false;

    public override ulong GetType() => TwilightHydra.MortarType.GetGameType();

    public override float GetGravity() => Fall;

    public override bool IsPickable() => true;

    public override bool IsOnFire() => true;

    public override void Tick()
    {
        base.Tick();
        if (_hasLanded && Fuse-- <= 0 && !Level.IsClientSide)
            Detonate();
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (Level.IsClientSide || source.GetEntity() is not LivingEntity attacker)
            return false;
        Vec3 aim = attacker.GetLookAngle();
        Shoot(aim.X, aim.Y, aim.Z, DeflectSpeed, DeflectSpread);
        HurtMarked = true;
        _hasLanded = false;
        Fuse += DeflectFuse;
        Owner = attacker;
        return true;
    }

    public override float GetBlockExplosionResistance(Explosion explosion, Level level, BlockPos pos,
        BlockState state)
    {
        float resistance = base.GetBlockExplosionResistance(explosion, level, pos, state);
        return _isBlasting && !s_protected.Contains(state.GetBlock())
            ? Math.Min(WeakestWall, resistance)
            : resistance;
    }

    protected override bool CanHit(Entity target)
    {
        LivingEntity owner = GetOwner();
        return target != owner && !(target is HydraPart part && part.LockParent() == owner);
    }

    protected override void HitEntity(Entity target)
    {
        if (!Level.IsClientSide)
            Detonate();
    }

    protected override void HitBlock(HitResult wall)
    {
        if (!Level.IsClientSide && (_isBlasting || wall.Direction != Direction.UP))
        {
            Detonate();
            return;
        }

        Yd = 0.0;
        _hasLanded = true;
    }

    private void Detonate()
    {
        bool isGriefing = Griefing.IsAllowed(Level);
        Level.Explode(this, X, Y, Z, _isBlasting ? LargeBlast : SmallBlast, isGriefing, isGriefing, false, false,
            false, 1.0f);
        foreach (Entity entity in new List<Entity>(Level.GetEntities(this, BoundingBox.Grow(1.0, 1.0, 1.0), null)))
            if ((!entity.IsFireImmune() || entity is Hydra or HydraPart) &&
                entity.Hurt(ForestStrike.Mortar(this, GetOwner()), Damage))
                entity.SetSecondsOnFire(BurnSeconds);
        Remove();
    }
}

using System;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Frost;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Projectiles;

public sealed class IceBomb : ForestProjectile
{
    internal const float Width = 1.0f;
    private const string TimerTag = "zone_timer";
    private const string LandedTag = "has_hit";
    private const float Fall = 0.025f;
    private const double TrailSpread = 0.5;
    private const int TrailCount = 5;
    private const double ZoneSpread = 3.5;
    private const int ZoneCount = 16;
    private const int LongestZone = 101;
    private const int SpreadTime = 99;
    private const int HurtInterval = 20;
    private const int LandingRange = 2;
    private const int ZoneRange = 3;
    private const int ZoneHeight = 2;
    private const int DirectStrength = 2;
    private const float FireproofDamage = 5.0f;
    private const int ChillTicks = 100;

    private int _timer = LongestZone;
    private bool _hasLanded;

    public IceBomb(Level level) : base(level) => SetSize(Width, Width);

    internal IceBomb(Level level, LivingEntity owner) : base(level, owner) => SetSize(Width, Width);

    public override ulong GetType() => TwilightProjectiles.IceBombType.GetGameType();

    public override float GetGravity() => _hasLanded ? 0.0f : Fall;

    public override void Tick()
    {
        base.Tick();
        if (!_hasLanded)
        {
            Trail(TwilightFrost.Snow, TrailSpread, TrailSpread, TrailCount);
            return;
        }

        --_timer;
        if (Level.IsClientSide)
        {
            Trail(TwilightFrost.Snow, ZoneSpread, 0.0, ZoneCount);
            return;
        }

        if (_timer == SpreadTime)
            Freeze(ZoneRange);
        if (_timer % HurtInterval == 0)
            HurtNearby();
        if (_timer > 0)
            return;
        Level.LevelEvent(LevelEvent.ParticlesDestroyBlock, new BlockPos(this),
            Block.GetStateId(Blocks.Ice.DefaultBlockState));
        Remove();
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(TimerTag, _timer);
        tag.PutBoolean(LandedTag, _hasLanded);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _timer = tag.GetInt(TimerTag);
        _hasLanded = tag.GetBoolean(LandedTag);
    }

    protected override bool CanHit(Entity target) => target != GetOwner() && base.CanHit(target);

    protected override void HitEntity(Entity target)
    {
        if (target is LivingEntity living)
            Hurt(living, DirectStrength);
    }

    protected override void HitBlock(HitResult wall)
    {
        Xd = 0.0;
        Yd = 0.0;
        Zd = 0.0;
        _hasLanded = true;
        Freeze(LandingRange);
    }

    private void Freeze(int range)
    {
        if (Level.IsClientSide)
            return;
        var center = new BlockPos(XOld, YOld, ZOld);
        for (int x = -range; x <= range; ++x)
        for (int z = -range; z <= range; ++z)
        {
            if (Math.Abs(x) == range && Math.Abs(z) == range)
                continue;
            for (int y = -range; y <= range; ++y)
                IceTerrain.Freeze(Level, center.Offset(x, y, z));
        }
    }

    private void HurtNearby()
    {
        LivingEntity owner = GetOwner();
        foreach (Entity entity in Level.GetEntitiesOfClass(typeof(LivingEntity),
                     BoundingBox.Grow(ZoneRange, ZoneHeight, ZoneRange)))
            if (entity != owner)
                Hurt((LivingEntity)entity, 1);
    }

    private void Hurt(LivingEntity victim, int strength)
    {
        if (Level.IsClientSide || TwilightFrost.IsImmune(victim))
            return;
        victim.Hurt(ForestStrike.Freeze(this, GetOwner()),
            (victim.IsFireImmune() ? FireproofDamage : 1.0f) * strength);
        Chill.Apply(victim, ChillTicks * strength, 0);
    }
}

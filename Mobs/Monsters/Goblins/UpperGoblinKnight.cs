using System;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Goblins;

public sealed class UpperGoblinKnight : GoblinKnight
{
    internal const int SpearLength = 60;
    internal const int SpearLands = 25;
    private const string ShieldTag = "hasShield";
    private const double Health = 30.0;
    private const double Pace = 0.28;
    private const double Attack = 8.0;
    private const double Armour = 20.0;
    private const double SpearPower = 12.0;
    private const int SpearChance = 2;
    private const double SpearReach = 1.25;
    private const double SpearDrop = 0.75;
    private const double SpearRadius = 1.5;
    private const int SpearSmoke = 50;
    private const double SmokeSpread = 0.1;
    private const float ShieldStrength = 10.0f;
    private const int ShieldLives = 3;
    private const int ShieldRest = 100;
    private const float DentSound = 0.25f;
    private const double SplashSpread = 0.25;
    private const double SplashSpeed = 0.75;

    private static readonly AttributeBoost s_armourBoost =
        new(SharedMonsterAttributes.Armor, "armor_boost", Armour, AttributeBoost.Add);
    private static readonly AttributeBoost s_spearBoost =
        new(SharedMonsterAttributes.AttackDamage, "spear_attack_boost", SpearPower, AttributeBoost.MultiplyBase);

    private static EntityDataAccessor<bool> s_armour;
    private static EntityDataAccessor<bool> s_shield;
    private static EntityDataAccessor<bool> s_shieldDisabled;

    private int _shieldHits;
    private int _shieldRest;

    public UpperGoblinKnight(Level level) : base(level) => HasShield = true;

    internal override MobKind Kind => LairMonsters.UpperGoblinKnight;

    internal int SpearTicks { get; private set; }

    internal bool IsSpearing => SpearTicks > 0;

    internal bool HasShield
    {
        get => EntityData.Get(s_shield);
        private set => EntityData.Set(s_shield, value, true);
    }

    internal bool IsShieldDisabled
    {
        get => EntityData.Get(s_shieldDisabled);
        private set => EntityData.Set(s_shieldDisabled, value, true);
    }

    private protected override EntityDataAccessor<bool> ArmourData => s_armour;

    private protected override AttributeBoost ArmourBoost => s_armourBoost;

    internal static void DefineData(ulong type)
    {
        s_armour = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_shield = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_shieldDisabled = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new SpearGoal(this), true);
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(3, new KnightMeleeGoal(this, () => IsSpearing), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this, false);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_shield, false);
        EntityData.Define(s_shieldDisabled, false);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (IsSpearing && (Level.IsClientSide || !IsNoAi()))
            --SpearTicks;
        if (Level.IsClientSide && IsShieldDisabled)
            Sweat();
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        if (IsShieldDisabled && ++_shieldRest > ShieldRest)
        {
            _shieldRest = 0;
            IsShieldDisabled = false;
        }

        if (GetVehicle() is Mob steed && GetTarget() == null)
            SetTarget(steed.GetTarget());
        if (!IsPassenger() && HasShield)
            BreakShield();
        s_spearBoost.Set(this, IsSpearing);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == (byte)EntityEvent.StartAttacking)
            SpearTicks = SpearLength;
        else
            base.HandleEntityEvent(@event, data);
    }

    public override bool DoHurtTarget(Entity target)
    {
        if (IsSpearing)
            return false;
        if (Random.NextInt(SpearChance) == 0)
        {
            SpearTicks = SpearLength;
            Level.BroadcastEntityEvent(this, (byte)EntityEvent.StartAttacking, 0);
            return false;
        }

        Swing(InteractionHand.MainHand);
        return base.DoHurtTarget(target);
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (source == DamageSource.InWall && IsPassenger())
            return false;
        if (!Level.IsClientSide && source.GetEntity() is { } attacker)
        {
            if (HasShield && IsHitInFront(attacker))
            {
                if (TakeHitOnShield(source, damage))
                    return false;
            }
            else if (HasShield && Random.NextBoolean())
                DentShield();

            ExposeBack(attacker);
        }

        return base.Hurt(source, damage);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(ShieldTag, HasShield);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        HasShield = tag.GetBoolean(ShieldTag);
    }

    internal void LandSpear()
    {
        Vec3 look = GetLookAngle();
        double x = X + look.X * SpearReach;
        double y = BoundingBox.MinY - (IsPassenger() ? SpearDrop : 0.0);
        double z = Z + look.Z * SpearReach;
        ((ServerLevel)Level).SendParticles(ParticleType.ParticleLargeSmoke, false, x, y, z, SpearSmoke, SmokeSpread,
            0.0, SmokeSpread, 0.0, null);
        bool hasHit = false;
        foreach (Entity victim in Level.GetEntities(this, AABB.NewPermanent(x - SpearRadius, y - SpearRadius,
                     z - SpearRadius, x + SpearRadius, y + SpearRadius, z + SpearRadius), null))
        {
            if (victim != GetVehicle())
                hasHit |= base.DoHurtTarget(victim);
        }

        if (hasHit)
            PlaySound(SoundEvents.PlayerAttackCrit, GetSoundVolume(), GetVoicePitch());
    }

    internal bool TakeHitOnShield(DamageSource source, float damage)
    {
        if (IsShieldDisabled)
            return false;
        var attacker = source.GetEntity() as LivingEntity;
        if (attacker?.GetMainHandItem().GetItem() is AxeItem)
        {
            IsShieldDisabled = true;
            PlaySound(SoundEvents.ShieldBreak, 1.0f, 0.8f + Random.NextFloat() * 0.4f);
            return true;
        }

        if (damage > ShieldStrength)
            DentShield();
        else
            PlaySound(SoundEvents.ShieldBlock, 1.0f, 0.8f + Random.NextFloat() * 0.4f);
        if (attacker != null)
            SetLastHurtByMob(attacker);
        return true;
    }

    private void DentShield()
    {
        PlaySound(SoundEvents.ZombieAttackIronDoor, DentSound, DentSound);
        if (++_shieldHits >= ShieldLives)
            BreakShield();
    }

    private void BreakShield()
    {
        ShowBroken();
        HasShield = false;
    }

    private void Sweat()
    {
        double width = BbWidth * SplashSpread;
        Level.AddParticle(ParticleType.ParticleSplash, X + (Random.NextDouble() - 0.5) * width, Y + GetEyeHeight(),
            Z + (Random.NextDouble() - 0.5) * width, (Random.NextDouble() - 0.5) * SplashSpeed, 0.0,
            (Random.NextDouble() - 0.5) * SplashSpeed, Array.Empty<int>());
    }
}

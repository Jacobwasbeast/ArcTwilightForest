using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

public class CarminiteGhastguard : Ghast, IHomebound
{
    internal const int FullCharge = 20;
    private const double Health = 30.0;
    private const double Sight = 64.0;
    private const float Wandering = 16.0f;
    private const int HomeRadius = 64;
    private const int LowestFlight = 64;
    private const int HighestFlight = 224;
    private const int AmbientTicks = 160;
    private const int Group = 8;
    private const int Nod = 500;

    private static EntityDataAccessor<bool> s_watching;
    private static EntityDataAccessor<bool> s_winding;

    private int _charge;
    private int _lastCharge;

    public CarminiteGhastguard(Level level) : base(level) => SetSize(Kind.Width, Kind.Height);

    internal virtual MobKind Kind => TowerMonsters.Ghastguard;
    internal virtual SoundEvent WarnSound => TowerMonsters.GhastguardWarn;
    internal virtual SoundEvent ShootSound => TowerMonsters.GhastguardShoot;
    internal virtual float WanderRange => Wandering;
    internal bool IsWatching => EntityData.Get(s_watching);
    HomeArea IHomebound.Home => Home;
    internal HomeArea Home { get; } = new(HomeRadius, LowestFlight, HighestFlight);

    internal static void DefineData()
    {
        ulong type = GameEntityType.Ghast;
        s_watching = SynchedEntityData.DefineId(TowerMonsters.Ghastguard.GameType, type,
            EntityDataSerializers.Boolean);
        s_winding = SynchedEntityData.DefineId(TowerMonsters.Ghastguard.GameType, type,
            EntityDataSerializers.Boolean);
    }

    public override ulong GetType() => Kind.GameType;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_watching, false);
        EntityData.Define(s_winding, false);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(5, new GhastFlightGoal(this), true);
        GoalSelector.AddGoal(7, new GhastLookGoal(this), true);
        GoalSelector.AddGoal(7, new StareGoal(this), true);
        TargetSelector.AddGoal(1, new MobNearestPlayerTargetGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Sight);
    }

    public override ResourceLocation GetDefaultLootTable() => Kind.Loot;

    public override SoundEvent GetAmbientSound() => Kind.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Kind.Voice.Hurt;

    public override SoundEvent GetDeathSound() => Kind.Voice.Death;

    public override int GetAmbientSoundInterval() => AmbientTicks;

    public override int GetMaxSpawnClusterSize() => Group;

    public override int GetMaxHeadXRot() => Nod;

    public override bool CanRide(Entity vehicle) => false;

    public override bool CheckSpawnRules() => Level.GetDifficulty() != Difficulty.Peaceful;

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        EntityData.Set(s_watching, GetTarget() is { } target && CanAttack(target), true);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (!Level.IsClientSide)
            return;
        TowerDust.Show(this);
        _lastCharge = _charge;
        _charge = EntityData.Get(s_winding) ? Math.Min(_charge + 1, FullCharge) : 0;
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        Home.Save(tag);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Home.Load(tag);
    }

    internal virtual bool CanAttack(LivingEntity target) => true;

    internal void ShowWinding(bool isWinding) => EntityData.Set(s_winding, isWinding, true);

    internal float GetCharge(float partialTicks) => Mth.Lerp(partialTicks, _lastCharge, _charge) / FullCharge;

    protected void SetStats(double health, double sight)
    {
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(health);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(sight);
    }
}

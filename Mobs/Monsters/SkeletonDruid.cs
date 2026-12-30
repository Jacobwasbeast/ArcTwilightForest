using System;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class SkeletonDruid : AbstractSkeleton
{
    private const string BabyTag = "IsBaby";
    private const float BabyScale = 0.5f;
    private const float BabyEyes = 0.93f;
    private const float BabyReward = 2.5f;
    private const int Light = 12;
    private const double BoltPace = 1.25;
    private const int BoltInterval = 60;
    private const float BoltRange = 5.0f;
    private const double BoltDrop = 2.7;
    private const double BoltArc = 0.2;
    private const float BoltSpeed = 0.6f;
    private const float BoltSpread = 6.0f;

    private static EntityDataAccessor<bool> s_baby;

    private readonly RangedAttackGoal _boltGoal;

    public SkeletonDruid(Level level) : base(level)
    {
        _boltGoal = new RangedAttackGoal(this, this, BoltPace, BoltInterval, BoltRange);
        FjDerivedCtorCalls();
        SetSize(TwilightMonsters.SkeletonDruid.Width, TwilightMonsters.SkeletonDruid.Height);
    }

    internal static void DefineData(ulong type) =>
        s_baby = SynchedEntityData.DefineId(type, EntityType.AbstractSkeleton, EntityDataSerializers.Boolean);

    internal static void Mount(Entity steed, DifficultyInstance difficulty, bool isBaby)
    {
        while (steed.GetPassengers().Count > 0 && steed.GetPassengers()[0].LockRef() is { } rider)
            steed = rider;
        var druid = new SkeletonDruid(steed.Level);
        druid.MoveTo(steed.X, steed.Y, steed.Z, steed.YRot, 0.0f);
        druid.SetBaby(isBaby);
        druid.FinalizeMobSpawn(difficulty, null, "");
        steed.Level.AddEntity(druid);
        druid.StartRiding(steed);
    }

    public override ulong GetType() => TwilightMonsters.SkeletonDruid.GameType;

    public override ResourceLocation GetDefaultLootTable() => TwilightMonsters.SkeletonDruid.Loot;

    public override SoundEvent GetAmbientSound() => TwilightMonsters.SkeletonDruid.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => TwilightMonsters.SkeletonDruid.Voice.Hurt;

    public override SoundEvent GetDeathSound() => TwilightMonsters.SkeletonDruid.Voice.Death;

    public override SoundEvent GetStepSound() => TwilightMonsters.SkeletonDruid.Voice.Step;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_baby, false);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        if (accessor.Id == s_baby.Id)
            Resize();
        base.OnSyncedDataUpdated(accessor);
    }

    public override bool IsBaby() => EntityData.Get(s_baby);

    public override void SetBaby(bool baby)
    {
        EntityData.Set(s_baby, baby, true);
        Resize();
        if (Level.IsClientSide)
            return;
        AttributeInstance speed = GetAttribute(SharedMonsterAttributes.MovementSpeed);
        speed.RemoveModifier(Zombie.SpeedModifierBaby);
        if (baby)
            speed.AddModifier(new AttributeModifier(Zombie.SpeedModifierBaby));
    }

    public override float GetEyeHeight() => IsBaby() ? BabyEyes : base.GetEyeHeight();

    public override int GetExperienceReward(Player player)
    {
        int reward = base.GetExperienceReward(player);
        return IsBaby() ? (int)(reward * BabyReward) : reward;
    }

    public override bool IsDarkEnoughToSpawn() => SpawnRules.IsDark(this, Light);

    public override void PopulateDefaultEquipmentSlots(DifficultyInstance difficulty)
    {
        SetItemSlot(EquipmentSlot.Mainhand,
            new ItemInstance(IsBaby() ? GameItems.Stick : GameItems.GoldenHoe));
    }

    public override void Tick()
    {
        bool hasNewWeapon = WeaponGoalPending;
        base.Tick();
        if (hasNewWeapon && !WeaponGoalPending && !Level.IsClientSide)
            ChooseGoal();
    }

    public override void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        if (GetMainHandItem().GetItem() is not HoeItem)
        {
            if (GetMainHandItem().GetItem() != GameItems.Stick)
                base.PerformRangedAttack(target, distanceFactor);
            return;
        }

        var bolt = new NatureBolt(Level, this);
        PlaySound(TwilightMonsters.DruidShoot, 1.0f, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        double x = target.X - X;
        double z = target.Z - Z;
        double arc = Math.Sqrt(x * x + z * z) * BoltArc;
        bolt.Shoot(x, target.Y + target.GetEyeHeight() - BoltDrop - Y + arc, z, BoltSpeed, BoltSpread);
        Level.AddEntity(bolt);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(BabyTag, IsBaby());
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        SetBaby(tag.GetBoolean(BabyTag));
    }

    private void ChooseGoal()
    {
        GoalSelector.RemoveGoal(_boltGoal);
        if (GetMainHandItem().GetItem() is not HoeItem)
            return;
        GoalSelector.RemoveGoal(MeleeGoal);
        GoalSelector.AddGoal(4, _boltGoal, false);
    }

    private void Resize()
    {
        float scale = IsBaby() ? BabyScale : 1.0f;
        SetSize(TwilightMonsters.SkeletonDruid.Width * scale, TwilightMonsters.SkeletonDruid.Height * scale);
    }
}

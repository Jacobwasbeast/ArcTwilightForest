using System;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

public sealed class LichMinion : Zombie
{
    private const int FuryTicks = 200;
    private const int FurySpeed = 2;
    private const int FuryStrength = 1;
    private const float StepVolume = 0.15f;

    public LichMinion(Level level) : base(level)
    {
    }

    internal Lich Master { get; set; }

    public override ulong GetType() => TwilightLich.Minion.GameType;

    public override void RegisterGoals()
    {
        CommonGoals.AddLooking(this, 8);
        GoalSelector.AddGoal(2, new ZombieAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(7, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        TargetSelector.AddGoal(1,
            new HurtByTargetGoal(this, false, Array.Empty<ulong>()).IgnoreDamageFrom(TwilightBosses.Lich.Mob.GameType),
            true);
        TargetSelector.AddGoal(2, new NearestAttackableTargetGoal(this, typeof(Player), true, false, false), true);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data ?? new ZombieGroupData(false, false, false), name);
        SetCanPickUpLoot(false);
        return data;
    }

    public override void PopulateDefaultEquipmentSlots(DifficultyInstance difficulty)
    {
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!base.Hurt(source, damage))
            return false;
        if (source.GetEntity() is not Lich)
            return true;
        AddEffect(new MobEffectInstance(MobEffects.MovementSpeed, FuryTicks, FurySpeed), null);
        AddEffect(new MobEffectInstance(MobEffects.DamageBoost, FuryTicks, FuryStrength), null);
        return true;
    }

    public override void AiStep()
    {
        if (!Level.IsClientSide)
        {
            Master ??= LichServants.FindMaster(this);
            if (Master == null || !Master.IsAlive())
                Hurt(DamageSource.OutOfWorld, float.MaxValue);
        }

        base.AiStep();
    }

    public override ResourceLocation GetDefaultLootTable() => TwilightLich.Minion.Loot;

    public override SoundEvent GetAmbientSound() => TwilightLich.Minion.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => TwilightLich.Minion.Voice.Hurt;

    public override SoundEvent GetDeathSound() => TwilightLich.Minion.Voice.Death;

    public override void PlayStepSound(BlockPos pos, Block block) =>
        PlaySound(TwilightLich.Minion.Voice.Step, StepVolume, 1.0f);
}

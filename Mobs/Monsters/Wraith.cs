using ArcTwilightForest.Combat;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Mobs.Goals.Flight;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class Wraith : FlyingMob, IEnemy, IHomebound
{
    private const double Health = 20.0;
    private const double Pace = 0.5;
    private const double Touch = 5.0;
    private const double HomePace = 0.85;
    private const int HomeRadius = 20;

    private readonly HomeArea _home = new(HomeRadius);

    public Wraith(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(TwilightMonsters.Wraith.Width, TwilightMonsters.Wraith.Height);
        MoveControl = new DriftMoveControl(this);
        NoPhysics = true;
        Categories |= (int)EntityCategoryFlags.Undead | (int)EntityCategoryFlags.Monster;
    }

    HomeArea IHomebound.Home => _home;

    public override ulong GetType() => TwilightMonsters.Wraith.GameType;

    public override ResourceLocation GetDefaultLootTable() => TwilightMonsters.Wraith.Loot;

    public override MobType GetMobType() => MobType.Undead;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(2, new FlyHomeGoal(this, HomePace), true);
        GoalSelector.AddGoal(4, new CloseAttackGoal(this), true);
        GoalSelector.AddGoal(5, new FlyToTargetGoal(this), true);
        GoalSelector.AddGoal(6, new FloatAroundGoal(this), true);
        GoalSelector.AddGoal(7, new FaceFlightGoal(this), true);
        TargetSelector.AddGoal(1, new MobNearestPlayerTargetGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttributes().RegisterAttribute(SharedMonsterAttributes.AttackDamage).SetBaseValue(Touch);
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide && Level.GetDifficulty() == Difficulty.Peaceful)
            Remove();
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (!base.Hurt(source, damage))
            return false;
        if (source.GetEntity() is LivingEntity attacker && attacker != this && attacker != GetVehicle() &&
            attacker is not Player { Abilities.Instabuild: true })
            SetTarget(attacker);
        return true;
    }

    public override bool DoHurtTarget(Entity target)
    {
        target.Hurt(ForestStrike.Haunt(this),
            (float)GetAttribute(SharedMonsterAttributes.AttackDamage).GetValue());
        return base.DoHurtTarget(target);
    }

    public override bool CanRide(Entity vehicle) => false;

    public override bool CheckSpawnRules()
    {
        return Level.GetDifficulty() != Difficulty.Peaceful && SpawnRules.IsDark(this, SpawnRules.NightLight) &&
               base.CheckSpawnRules();
    }

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
    }

    public override SoundEvent GetAmbientSound() => TwilightMonsters.Wraith.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => TwilightMonsters.Wraith.Voice.Hurt;

    public override SoundEvent GetDeathSound() => TwilightMonsters.Wraith.Voice.Death;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        _home.Save(tag);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _home.Load(tag);
    }
}

using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class MosquitoSwarm : ForestMonster
{
    private const double Health = 12.0;
    private const double Pace = 0.23;
    private const double Bite = 3.0;
    private const float Hop = 2.1f;
    private const int EasyHunger = 140;
    private const int NormalHunger = 300;
    private const int HardHunger = 600;

    public MosquitoSwarm(Level level) : base(level) => MaxUpStep = Hop;

    internal override MobKind Kind => TwilightMonsters.MosquitoSwarm;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(3, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(6, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public override bool DoHurtTarget(Entity target)
    {
        if (!base.DoHurtTarget(target))
            return false;
        if (target is LivingEntity victim)
            victim.AddEffect(new MobEffectInstance(MobEffects.Hunger, GetHungerTime()), null);
        return true;
    }

    public override void PlayStepSound(BlockPos pos, Block block)
    {
    }

    public override bool DisplayFireAnimation() => false;

    public override bool CanRide(Entity vehicle) => false;

    public override int GetMaxSpawnClusterSize() => 1;

    private int GetHungerTime()
    {
        Difficulty difficulty = Level.GetDifficulty();
        if (difficulty == Difficulty.Easy)
            return EasyHunger;
        return difficulty == Difficulty.Hard ? HardHunger : NormalHunger;
    }
}

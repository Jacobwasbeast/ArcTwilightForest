using System;
using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class SlimeBeetle : ForestMonster, IRangedAttackMob
{
    private const double Health = 25.0;
    private const double Pace = 0.23;
    private const double Bite = 4.0;
    private const float ShyRange = 3.0f;
    private const double ShyPace = 1.25;
    private const double FleePace = 2.0;
    private const int ShotInterval = 30;
    private const float ShotRange = 10.0f;
    private const double ShotDrop = 1.1;
    private const double ShotArc = 0.2;
    private const float ShotSpeed = 0.6f;
    private const float ShotSpread = 6.0f;

    public SlimeBeetle(Level level) : base(level)
    {
    }

    internal override MobKind Kind => LairMonsters.SlimeBeetle;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new AvoidEntityGoal(this, typeof(Player), ShyRange, ShyPace, FleePace), true);
        GoalSelector.AddGoal(3, new RangedAttackGoal(this, this, 1.0, ShotInterval, ShotRange), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        var blob = new SlimeBlob(Level, this);
        PlaySound(LairMonsters.SlimeBeetleSquish, 1.0f, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        double x = target.X - X;
        double z = target.Z - Z;
        double arc = Math.Sqrt(x * x + z * z) * ShotArc;
        blob.Shoot(x, target.Y + target.GetEyeHeight() - ShotDrop - blob.Y + arc, z, ShotSpeed, ShotSpread);
        Level.AddEntity(blob);
    }
}

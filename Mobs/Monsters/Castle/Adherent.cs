using ArcTwilightForest.Mobs.Goals;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Castle;

public sealed class Adherent : ForestMonster, IRangedAttackMob
{
    private const double Health = 20.0;
    private const double Pace = 0.25;
    private const double Attack = 2.0;
    private const int ShotInterval = 60;
    private const float ShotRange = 10.0f;
    private const double ShotDrop = 1.1;
    private const float ShotSpeed = 0.6f;
    private const float ShotSpread = 10.0f;
    private const float SkillGain = 4.0f;

    public Adherent(Level level) : base(level)
    {
    }

    internal override MobKind Kind => CastleMonsters.Adherent;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new RestrictSunGoal(this), true);
        GoalSelector.AddGoal(3, new FleeSunGoal(this, 1.0), true);
        GoalSelector.AddGoal(4, new RangedAttackGoal(this, this, 1.0, ShotInterval, ShotRange), true);
        CommonGoals.AddIdling(this, 5, 6);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }

    public override bool CanRide(Entity vehicle) => false;

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        var bolt = new NatureBolt(Level, this);
        PlaySound(SoundEvents.GhastShoot, 1.0f, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        bolt.LobAt(target, ShotDrop, ShotSpeed, ShotSpread - Level.GetDifficulty().Id * SkillGain);
        Level.AddEntity(bolt);
    }
}

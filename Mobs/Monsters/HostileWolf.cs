using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters;

public class HostileWolf : ForestMonster
{
    internal const float RaisedTail = 1.5393804f;
    internal const float LoweredTail = Mth.PI / 5.0f;
    private const double Health = 20.0;
    private const double Pace = 0.3;
    private const double Bite = 2.0;
    private const float Leap = 0.4f;
    private const float Volume = 0.4f;
    private const float TargetVolume = 4.0f;
    private const int PreyInterval = 10;

    public HostileWolf(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightMonsters.HostileWolf;

    private protected virtual SoundEvent TargetSound => TwilightMonsters.HostileWolfTarget;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new LeapAtTargetGoal(this, Leap), true);
        GoalSelector.AddGoal(3, new MeleeAttackGoal(this, 1.0, true), true);
        CommonGoals.AddIdling(this, 4, 5);
        CommonGoals.AddHunting(this);
        TargetSelector.AddGoal(3, HuntFor(typeof(Animal), WolfLocal.PreyPredicate), true);
        TargetSelector.AddGoal(4, HuntFor(typeof(Turtle), Turtle.BabyOnLandSelector), true);
        TargetSelector.AddGoal(5, new NearestAttackableTargetGoal(this, typeof(AbstractSkeleton), false, false, false),
            true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public override void SetTarget(LivingEntity target)
    {
        if (target != null && target != GetTarget())
            PlaySound(TargetSound, TargetVolume, GetVoicePitch());
        base.SetTarget(target);
    }

    public override bool IsDarkEnoughToSpawn() => SpawnRules.IsInHedgeMaze(this) || base.IsDarkEnoughToSpawn();

    public override float GetSoundVolume() => Volume;

    private NearestAttackableTargetGoal HuntFor(System.Type prey, ConsolesForever.Util.Predicate<Entity> filter) =>
        new(this, prey, PreyInterval, false, false, filter, false, false);
}

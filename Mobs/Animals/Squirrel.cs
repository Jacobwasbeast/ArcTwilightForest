using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class Squirrel : ForestAnimal
{
    private const double Health = 6.0;
    private const double Pace = 0.3;
    private const double Walk = 0.8;
    private const double Dash = 1.4;
    private const float PlayerDistance = 2.0f;
    private const float HunterDistance = 8.0f;

    private static readonly Bait s_bait = new("squirrel");
    private static readonly GroundTaste s_taste = new(12.0f, 15.0f, 10.0f);

    public Squirrel(Level level) : base(level)
    {
        MaxUpStep = 1.0f;
    }

    internal override MobKind Kind => TwilightAnimals.Squirrel;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 1.38), true);
        GoalSelector.AddGoal(2, new TemptGoal(this, 1.0, s_bait.Items, true), true);
        GoalSelector.AddGoal(3, new AvoidEntityGoal(this, typeof(Player), PlayerDistance, Walk, Dash), true);
        GoalSelector.AddGoal(3, new AvoidEntityGoal(this, typeof(Wolf), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(3, new AvoidEntityGoal(this, typeof(Cat), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(3, new AvoidEntityGoal(this, typeof(Ocelot), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(3, new AvoidEntityGoal(this, typeof(Fox), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new WaterAvoidingRandomStrollGoal(this, 1.25), true);
        GoalSelector.AddGoal(7, new LookAtPlayerGoal(this, typeof(Player), 6.0f), true);
        GoalSelector.AddGoal(8, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override float GetWalkTargetValue(BlockPos pos) => s_taste.Rate(Level, pos);

    public override bool IsFood(ItemInstance stack) => false;
}

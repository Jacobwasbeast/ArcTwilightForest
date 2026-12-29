using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class Boar : ForestAnimal
{
    private const double Health = 10.0;
    private const double Pace = 0.25;

    private static readonly Bait s_bait = new("boar");
    private static readonly Item[] s_stick = { ConsolesForever.Items.Items.CarrotOnAStick };

    public Boar(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightAnimals.Boar;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 1.25), true);
        GoalSelector.AddGoal(3, new BreedGoal(this, 1.0), true);
        GoalSelector.AddGoal(4, new TemptGoal(this, 1.2, s_stick, false), true);
        GoalSelector.AddGoal(4, new TemptGoal(this, 1.2, s_bait.Items, false), true);
        GoalSelector.AddGoal(5, new FollowParentGoal(this, 1.1), true);
        GoalSelector.AddGoal(6, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(7, new LookAtPlayerGoal(this, typeof(Player), 6.0f), true);
        GoalSelector.AddGoal(8, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);

    public override AgableMob GetBreedOffspring(AgableMob partner) => new Boar(Level);
}

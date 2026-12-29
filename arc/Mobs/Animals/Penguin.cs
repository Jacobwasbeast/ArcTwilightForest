using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class Penguin : ForestBird
{
    private const double Health = 10.0;
    private const double Pace = 0.2;
    private const float GlanceChance = 0.02f;

    private static readonly Bait s_bait = new("penguin");
    private static readonly Tag<Block> s_homes = TagRegistry.Block(TwilightRegistry.Id("penguins_spawnable_on"));

    public Penguin(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightAnimals.Penguin;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 1.75), true);
        GoalSelector.AddGoal(2, new BreedGoal(this, 1.0), true);
        GoalSelector.AddGoal(3, new TemptGoal(this, 0.75, s_bait.Items, false), true);
        GoalSelector.AddGoal(4, new FollowParentGoal(this, 1.15), true);
        GoalSelector.AddGoal(5, new RandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new LookAtPlayerGoal(this, typeof(Player), 6.0f), true);
        GoalSelector.AddGoal(7, new LookAtPlayerGoal(this, typeof(Penguin), 5.0f, GlanceChance), true);
        GoalSelector.AddGoal(8, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override bool CheckSpawnRules() =>
        s_homes.Contains(Level.GetBlockState(new BlockPos(this).Below()).GetBlock());

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);

    public override AgableMob GetBreedOffspring(AgableMob partner) => new Penguin(Level);
}

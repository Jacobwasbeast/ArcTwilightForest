using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Castle;

public sealed class HarbingerCube : ForestMonster
{
    private const double Health = 40.0;
    private const double Pace = 0.23;
    private const double Attack = 2.0;

    public HarbingerCube(Level level) : base(level)
    {
    }

    internal override MobKind Kind => CastleMonsters.HarbingerCube;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        CommonGoals.AddIdling(this, 1, 2);
        CommonGoals.AddHunting(this);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Attack);
    }
}

using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

public sealed class CarminiteBroodling : SwarmSpider
{
    private const double Health = 7.0;
    private const double Pace = 0.3;
    private const double Bite = 4.0;
    private const int Reward = 3;

    public CarminiteBroodling(Level level) : base(level) => ExperienceReward = Reward;

    internal override MobKind Kind => TowerMonsters.Broodling;

    protected override bool BringsRider => false;

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }
}

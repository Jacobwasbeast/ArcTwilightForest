using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class KingSpider : ForestSpider
{
    private const double Health = 30.0;
    private const double Pace = 0.35;
    private const double Bite = 6.0;
    private const double Saddle = 0.85;

    public KingSpider(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightMonsters.KingSpider;

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public override bool OnLadder() => false;

    public override double GetRideHeight() => BbHeight * Saddle;

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data, name);
        SkeletonDruid.Mount(this, difficulty, false);
        return data;
    }
}

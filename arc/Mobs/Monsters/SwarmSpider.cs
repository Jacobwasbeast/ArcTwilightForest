using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public class SwarmSpider : DaySpider
{
    private const double Health = 3.0;
    private const double Pace = 0.3;
    private const double Bite = 1.0;
    private const int BiteChance = 4;
    private const int RiderChance = 200;
    private const int Swarm = 6;
    private const int Reward = 2;

    public SwarmSpider(Level level) : base(level) => ExperienceReward = Reward;

    internal override MobKind Kind => TwilightMonsters.SwarmSpider;

    protected virtual bool BringsRider => Random.NextInt(RiderChance) == 0;

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public override bool DoHurtTarget(Entity target) =>
        Random.NextInt(BiteChance) == 0 && base.DoHurtTarget(target);

    public override int GetMaxSpawnClusterSize() => Swarm;

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data, string name)
    {
        data = base.FinalizeMobSpawn(difficulty, data, name);
        if (GetPassengers().Count > 0 || BringsRider)
        {
            EjectPassengers();
            SkeletonDruid.Mount(this, difficulty, true);
        }

        return data;
    }
}

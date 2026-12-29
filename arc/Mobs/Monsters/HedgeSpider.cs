using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class HedgeSpider : DaySpider
{
    public HedgeSpider(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightMonsters.HedgeSpider;
}

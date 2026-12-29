using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Bows;

public sealed class SeekerBowItem : ForestBowItem
{
    protected override Arrow Fletch(Level level, Player player, Arrow plain) => new SeekerArrow(level, player, plain);
}

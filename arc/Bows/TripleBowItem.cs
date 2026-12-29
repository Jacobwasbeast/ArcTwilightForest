using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Bows;

public sealed class TripleBowItem : ForestBowItem
{
    private const float Speed = 2.5f;
    private const double Spread = 0.15;

    internal override void Strike(Arrow arrow, Player shooter, LivingEntity target) => target.InvulnerableTime = 0;

    protected override void Shoot(Level level, Player player, ItemInstance bow, ItemInstance ammo, float power,
        bool isFree)
    {
        for (int side = -1; side <= 1; ++side)
        {
            Arrow arrow = MakeArrow(level, player, bow, ammo, power, Speed, isFree || side != 0);
            arrow.Yd += Spread * side;
            level.AddEntity(arrow);
        }
    }
}

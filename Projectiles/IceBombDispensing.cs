using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

internal sealed class IceBombDispensing : AbstractProjectileDispenseBehavior
{
    public override IProjectile GetProjectile(Level level, IPosition position, ItemInstance itemInstance)
    {
        var bomb = new IceBomb(level);
        bomb.SetPos(position.GetX(), position.GetY(), position.GetZ());
        return bomb;
    }
}

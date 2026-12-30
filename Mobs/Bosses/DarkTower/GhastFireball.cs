using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

internal sealed class GhastFireball : LargeFireball
{
    private const float Damage = 16.0f;
    private const float Blast = 1.0f;

    internal GhastFireball(Level level, UrGhast owner, double x, double y, double z) : base(level, owner, x, y, z)
    {
    }

    public override void OnHit(HitResult result)
    {
        if (Level.IsClientSide || result.Entity is Fireball)
            return;
        result.Entity?.Hurt(DamageSource.CreateFireball(this, Owner), Damage);
        Level.Explode(null, X, Y, Z, Blast, Griefing.IsAllowed(Level), false, false, false, false, -1.0f);
        Remove();
    }
}

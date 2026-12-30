using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Fireball))]
public static class FireballDodgeHooks
{
    [WrapCall("Tick", "Fireball::OnHit")]
    public static bool Hitting(Fireball projectile, ref HitResult hit) =>
        hit.Entity == null || !PerfectDodge.Avoids(projectile, hit.Entity);
}

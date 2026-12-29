using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ThrowableProjectile))]
public static class ThrownDodgeHooks
{
    [WrapCall("Tick", "ThrowableProjectile::OnHit")]
    public static bool Hitting(ThrowableProjectile projectile, ref HitResult hit, ref bool result) =>
        hit.Entity == null || !PerfectDodge.Avoids(projectile, hit.Entity);
}

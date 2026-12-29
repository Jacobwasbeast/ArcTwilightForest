using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ShulkerBullet))]
public static class BulletDodgeHooks
{
    [WrapCall("Tick", "ShulkerBullet::OnHit")]
    public static bool Hitting(ShulkerBullet projectile, ref HitResult hit) =>
        hit.Entity == null || !PerfectDodge.Avoids(projectile, hit.Entity);
}

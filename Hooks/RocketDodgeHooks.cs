using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(FireworksRocketEntity))]
public static class RocketDodgeHooks
{
    [WrapCall("Tick", "FireworksRocketEntity::OnHit")]
    public static bool Hitting(FireworksRocketEntity projectile, ref HitResult hit) =>
        hit.Entity == null || !PerfectDodge.Avoids(projectile, hit.Entity);
}

using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LlamaSpit))]
public static class SpitDodgeHooks
{
    [WrapCall("Tick", "LlamaSpit::OnHit")]
    public static bool Hitting(LlamaSpit projectile, ref HitResult hit, ref bool result) =>
        hit.Entity == null || !PerfectDodge.Avoids(projectile, hit.Entity);
}

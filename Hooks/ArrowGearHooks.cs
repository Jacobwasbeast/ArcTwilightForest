using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(AbstractRotatedItemProjectile))]
public static class ArrowGearHooks
{
    [Inject("FindHitEntity", At.Return)]
    public static void Dodging(AbstractRotatedItemProjectile self, Vec3 from, Vec3 to, ref CallbackInfo ci,
        ref Entity result)
    {
        if (result != null && PerfectDodge.Avoids(self, result))
            result = null;
    }

    [Inject("OnHit", At.Head)]
    public static void Returning(AbstractRotatedItemProjectile self, HitResult hit, ref CallbackInfo ci,
        ref bool result)
    {
        if (hit.Entity != null || !ArrowMagnetism.Returns(self))
            return;
        result = true;
        ci.Cancel();
    }
}

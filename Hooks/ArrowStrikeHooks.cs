using Arc;
using ArcTwilightForest.Bows;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Arrow))]
public static class ArrowStrikeHooks
{
    [Inject("OnHitEntity", At.Head)]
    public static void Striking(Arrow self, HitResult hit, ref CallbackInfo ci) =>
        ArrowOrigins.Strike(self, hit.Entity);
}

using Arc;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ItemEntity))]
public static class BombedItemHooks
{
    [Inject("Hurt", At.Head)]
    public static void Hurting(ItemEntity self, DamageSource source, float damage, ref CallbackInfo ci,
        ref bool result)
    {
        if (source.GetDirectEntity() is not LichBomb)
            return;
        result = false;
        ci.Cancel();
    }
}

using Arc;
using ArcTwilightForest.Trinkets;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LivingEntity))]
public static class FatigueHooks
{
    [Inject("CanBeAffected", At.Head)]
    public static void Tiring(LivingEntity self, MobEffectInstance effectInstance, ref CallbackInfo ci,
        ref bool result)
    {
        if (effectInstance.Effect != MobEffects.DigSlowdown || !PocketWatchItem.IsHeldBy(self))
            return;
        result = false;
        ci.Cancel();
    }
}

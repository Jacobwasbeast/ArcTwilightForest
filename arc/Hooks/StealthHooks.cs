using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Entity))]
public static class StealthHooks
{
    [Inject("IsInvisible", At.Return)]
    public static void Hiding(Entity self, ref CallbackInfo ci, ref bool result) =>
        result = result || self is LivingEntity wearer && wearer.IsSneaking() && Upgrades.Stealth.IsWorking(wearer);
}

using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PhantomPlayerSelector))]
public static class SleeplessHooks
{
    [Inject("Apply", At.Return)]
    public static void Choosing(PhantomPlayerSelector self, Player player, ref CallbackInfo ci, ref bool result) =>
        result = result && !Upgrades.AllNightGoggles.IsWorking(player);
}

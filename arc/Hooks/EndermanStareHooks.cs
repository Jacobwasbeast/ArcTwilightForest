using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(EnderMan))]
public static class EndermanStareHooks
{
    [Inject("IsLookingAtMe", At.Head)]
    public static void Staring(EnderMan self, Player player, ref CallbackInfo ci, ref bool result)
    {
        if (!Upgrades.AllNightGoggles.IsWorking(player))
            return;
        result = false;
        ci.Cancel();
    }
}

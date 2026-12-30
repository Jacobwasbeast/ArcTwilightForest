using Arc;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(HUDScene))]
public static class MountHeartHooks
{
    [Inject("UpdateVehicleHealth", At.Head)]
    public static void Showing(HUDScene self, MultiplayerLocalPlayer player, ref CallbackInfo ci)
    {
        if (player.GetVehicle() is not IHostileMount)
            return;
        self.SetRidingHorse(false, false, 0);
        self.HorseHealthVisible = false;
        ci.Cancel();
    }
}

using Arc;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcTwilightForest.Prospecting;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LocalPlayerInteraction))]
public static class MeterWipeHooks
{
    [Inject("Click", At.Head)]
    public static void Clicking(LocalPlayer localPlayer, int button, ref CallbackInfo ci, ref byte result)
    {
        if (button != 0 || localPlayer.MissTime > 0 || localPlayer.IsUsingItem() || !MeterWipe.CanWipe(localPlayer))
            return;
        HitResult hit = localPlayer.Minecraft.HitResult;
        if (hit == null || hit.Type == HitResultType.Miss)
            ClientPlayNetworking.Send(MeterWipe.Channel, PacketByteBufs.Create());
    }
}

using Arc;
using ArcTwilightForest.Rendering.Travellers;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(CameraSetup))]
public static class GoggleViewHooks
{
    [Inject("GetFov", At.Return)]
    public static void Viewing(GameRenderer gameRenderer, float amount, bool useSmoothing, ref CallbackInfo ci,
        ref float result)
    {
        if (useSmoothing && Minecraft.GetInstance().Player is { } player)
            result *= GoggleZoom.FindView(player, amount);
    }
}

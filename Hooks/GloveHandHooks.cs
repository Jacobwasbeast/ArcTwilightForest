using Arc;
using ArcTwilightForest.Rendering.Travellers;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PlayerRenderer))]
public static class GloveHandHooks
{
    [Inject("RenderRightHand", At.Return)]
    public static void DrawingRight(PlayerRenderer self, Player player, ref CallbackInfo ci) =>
        GloveHand.Draw(player, true);

    [Inject("RenderLeftHand", At.Return)]
    public static void DrawingLeft(PlayerRenderer self, Player player, ref CallbackInfo ci) =>
        GloveHand.Draw(player, false);
}

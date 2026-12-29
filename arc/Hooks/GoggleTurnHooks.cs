using Arc;
using ArcTwilightForest.Rendering.Travellers;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Entity))]
public static class GoggleTurnHooks
{
    [Inject("Turn", At.Head)]
    public static void Turning(Entity self, ref float yRotDelta, ref float xRotDelta, ref CallbackInfo ci) =>
        Slow(self, ref yRotDelta, ref xRotDelta);

    [Inject("InterpolateTurn", At.Head)]
    public static void Easing(Entity self, ref float yRotDelta, ref float xRotDelta, ref CallbackInfo ci) =>
        Slow(self, ref yRotDelta, ref xRotDelta);

    private static void Slow(Entity turning, ref float yRotDelta, ref float xRotDelta)
    {
        float share = GoggleZoom.FindTurnShare(turning);
        yRotDelta *= share;
        xRotDelta *= share;
    }
}

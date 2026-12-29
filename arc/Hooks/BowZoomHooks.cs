using System;
using Arc;
using ArcTwilightForest.Bows;
using ConsolesForever.Client.Players;
using ConsolesForever.Items.Combat;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(AbstractClientPlayer))]
public static class BowZoomHooks
{
    private const float Zoom = 0.15f;

    [Inject("GetFieldOfViewModifier", At.Return)]
    public static void Zooming(AbstractClientPlayer self, ref CallbackInfo ci, ref float result)
    {
        if (!self.IsUsingItem() || self.UseItem.GetItem() is not ForestBowItem)
            return;
        float draw = Math.Min(1.0f, self.GetTicksUsingItem() / (float)BowItem.GetMaxBowDuration());
        result *= 1.0f - draw * draw * Zoom;
    }
}

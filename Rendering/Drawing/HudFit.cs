using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering.Drawing;

internal static class HudFit
{
    private const int RowsAboveStatus = 20;

    internal static void Begin(HudDrawContext context, int right, int bottom)
    {
        float room = context.StatusTop - RowsAboveStatus;
        float scale = right > context.HotbarLeft && bottom > room ? room / bottom : 1.0f;
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(scale, scale, 1.0f);
    }

    internal static void End() => GlStateManager.PopMatrix();
}

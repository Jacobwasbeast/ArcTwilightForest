using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering.Mobs;

internal static class Translucency
{
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;

    internal static void Begin(float shade, float opacity)
    {
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.Color4f(shade, shade, shade, opacity);
    }

    internal static void End()
    {
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableBlend();
    }
}

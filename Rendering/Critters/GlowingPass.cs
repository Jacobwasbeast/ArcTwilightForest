using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Critters;

internal static class GlowingPass
{
    private const float FullLight = 240.0f;
    private const int LightWidth = 65536;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float FaintestAlpha = 0.01f;
    private const float UsualAlpha = 0.1f;

    internal static void Begin(float alpha)
    {
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.AlphaFunc(GlStateManager.GLGreater, FaintestAlpha);
        GlStateManager.DisableCull();
        GlStateManager.DepthMask(false);
        GlStateManager.MultiTexCoord2f(FullLight, FullLight);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, alpha);
    }

    internal static void End(LivingEntity holder)
    {
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DepthMask(true);
        GlStateManager.EnableCull();
        GlStateManager.AlphaFunc(GlStateManager.GLGreater, UsualAlpha);
        GlStateManager.DisableBlend();
        if (holder == null)
            return;
        int light = holder.GetLightColor();
        GlStateManager.MultiTexCoord2f(light % LightWidth, light / LightWidth);
    }
}

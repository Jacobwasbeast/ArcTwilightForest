using Arc;
using ArcTwilightForest.Rendering.Sky;
using ConsolesForever.Client.Renderer;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(EyePassRenderer))]
public static class TwilightSkyHooks
{
    [WrapCall("RenderEyePass", "SkyRenderer::RenderSky")]
    public static bool DrawingSky(ref LevelRenderer renderer, ref float partialTick)
    {
        return !TwilightSky.Draw(renderer, partialTick);
    }
}

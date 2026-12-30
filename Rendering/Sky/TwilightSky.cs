using ArcTwilightForest.Terrain;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Shaders;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Sky;

internal static class TwilightSky
{
    private const int SourceAlpha = 4;
    private const int One = 1;
    private const float QuarterTurn = 90.0f;
    private const float FullTurn = 360.0f;

    internal static bool Draw(LevelRenderer renderer, float partialTick)
    {
        Level level = renderer.Minecraft.Level;
        if (level.Dimension is not TwilightDimension)
            return false;
        Vec3 color = level.GetSkyColor(renderer.Minecraft.CameraEntity, partialTick);
        GlStateManager.DisableTexture();
        GlStateManager.DepthMask(false);
        GlStateManager.EnableFog();
        GlStateManager.Color3f((float)color.X, (float)color.Y, (float)color.Z);
        GlStateManager.CallList(renderer.SkyList);
        DrawStars(level.GetTimeOfDay(partialTick));
        ShaderFrameState.SetStage((int)ShaderRenderStage.Void);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.EnableTexture();
        GlStateManager.EnableFog();
        GlStateManager.DepthMask(true);
        return true;
    }

    private static void DrawStars(float time)
    {
        GlStateManager.DisableFog();
        GlStateManager.DisableAlphaTest();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, One);
        Lighting.TurnOff();
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(-QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(time * FullTurn, 1.0f, 0.0f, 0.0f);
        ShaderFrameState.SetStage((int)ShaderRenderStage.Stars);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        TwilightStars.Draw();
        GlStateManager.PopMatrix();
        GlStateManager.DisableBlend();
        GlStateManager.EnableAlphaTest();
    }
}

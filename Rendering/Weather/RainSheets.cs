using System;
using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Weather;

internal static class RainSheets
{
    internal const int FullBright = 0xF000F0;

    private const int GridWidth = 32;
    private const int GridCenter = 16;
    private const int NormalBlendSource = 4;
    private const int NormalBlendTarget = 5;
    private const int Greater = 4;
    private const float FaintestPixel = 0.01f;
    private const float TextureRate = 0.25f;

    private static GameRenderer s_renderer;
    private static Vec3 s_camera;
    private static bool s_isDrawing;

    internal static void Begin(WorldRenderContext context)
    {
        s_renderer = context.GameRenderer();
        s_camera = context.CameraPosition();
        s_renderer.TurnOnLightLayer(context.TickDelta());
        GlStateManager.DisableCull();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(NormalBlendSource, NormalBlendTarget);
        GlStateManager.AlphaFunc(Greater, FaintestPixel);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }

    internal static void End(WorldRenderContext context)
    {
        Finish();
        GlStateManager.EnableCull();
        GlStateManager.DisableBlend();
        s_renderer.TurnOffLightLayer(context.TickDelta());
    }

    internal static void Start(ResourceLocation texture)
    {
        Finish();
        s_renderer.Minecraft.Textures.BindTexture(texture);
        Tesselator.GetInstance().Builder.Begin();
        s_isDrawing = true;
    }

    internal static float GetNearness(int x, int z, float range)
    {
        float offsetX = (float)(x + 0.5 - s_camera.X);
        float offsetZ = (float)(z + 0.5 - s_camera.Z);
        return Math.Max(1.0f - (offsetX * offsetX + offsetZ * offsetZ) / (range * range), 0.0f);
    }

    internal static void Draw(int blockX, int blockZ, int bottom, int top, float shiftU, float shiftV, int light)
    {
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        int gridX = Math.Clamp(blockX - Mth.Floor(s_camera.X) + GridCenter, 0, GridWidth - 1);
        int gridZ = Math.Clamp(blockZ - Mth.Floor(s_camera.Z) + GridCenter, 0, GridWidth - 1);
        float halfX = s_renderer.RainSizeX[gridZ * GridWidth + gridX] * 0.5f;
        float halfZ = s_renderer.RainSizeZ[gridZ * GridWidth + gridX] * 0.5f;
        float x = (float)(blockX + 0.5 - s_camera.X);
        float z = (float)(blockZ + 0.5 - s_camera.Z);
        float low = (float)(bottom - s_camera.Y);
        float high = (float)(top - s_camera.Y);
        float lowV = bottom * TextureRate + shiftV;
        float highV = top * TextureRate + shiftV;
        builder.Tex2(light);
        builder.VertexUV(x - halfX, low, z - halfZ, shiftU, lowV);
        builder.VertexUV(x + halfX, low, z + halfZ, 1.0f + shiftU, lowV);
        builder.VertexUV(x + halfX, high, z + halfZ, 1.0f + shiftU, highV);
        builder.VertexUV(x - halfX, high, z - halfZ, shiftU, highV);
    }

    private static void Finish()
    {
        if (!s_isDrawing)
            return;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.End();
        builder.Offset(0.0f, 0.0f, 0.0f);
        s_isDrawing = false;
    }
}

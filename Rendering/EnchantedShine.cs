using System;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering;

internal static class EnchantedShine
{
    private const int Equal = 2;
    private const int LessOrEqual = 3;
    private const int SourceColour = 2;
    private const int One = 1;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const int TextureMatrix = 2;
    private const int ModelMatrix = 0;
    private const float TextureScale = 0.125f;
    private const float Shift = 8.0f;

    internal static void Draw(Action drawShape)
    {
        GlStateManager.DepthFunc(Equal);
        GlStateManager.DisableLighting();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceColour, One);
        Minecraft.GetInstance().Textures.BindTexture(ItemRenderer.EnchantGlintLocation);
        GlStateManager.Color4f(0.38f, 0.19f, 0.608f, 1.0f);
        DrawPass(drawShape, 3000L, Shift, -50.0f);
        DrawPass(drawShape, 4873L, -Shift, 10.0f);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.EnableLighting();
        GlStateManager.DepthFunc(LessOrEqual);
    }

    private static void DrawPass(Action drawShape, long period, float shift, float angle)
    {
        GlStateManager.MatrixMode(TextureMatrix);
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(TextureScale, TextureScale, TextureScale);
        GlStateManager.Translatef(Minecraft.CurrentTimeMillis() % period / (float)period * shift, 0.0f, 0.0f);
        GlStateManager.Rotatef(angle, 0.0f, 0.0f, 1.0f);
        GlStateManager.MatrixMode(ModelMatrix);
        drawShape();
        GlStateManager.MatrixMode(TextureMatrix);
        GlStateManager.PopMatrix();
        GlStateManager.MatrixMode(ModelMatrix);
    }
}

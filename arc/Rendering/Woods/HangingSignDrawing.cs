using System;
using ArcTwilightForest.Woods.Signs;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Woods;

internal static class HangingSignDrawing
{
    private const float PivotHeight = 0.625f;
    private const float TextHeight = -0.32f;
    private const float TextDepth = 0.073f;
    private const float TextScale = 0.9f / 64.0f;
    private const int LineHeight = 9;
    private const int WidestLine = 60;
    private const int LineCount = 4;
    private const uint Solid = 0xff000000;

    private static readonly HangingSignModel s_model = new();

    internal static void Draw(SignRenderer renderer, SignBlockEntity sign, HangingSignBlock block, BlockState state,
        double x, double y, double z, int breakProgress)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + PivotHeight, (float)z + 0.5f);
        GlStateManager.Rotatef(-block.GetTurn(state), 0.0f, 1.0f, 0.0f);
        Minecraft.GetInstance().Textures.BindTexture(breakProgress >= 0
            ? BlockEntityRenderer.BreakingLocations[breakProgress]
            : SignArt.GetHanging(block));
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(1.0f, -1.0f, -1.0f);
        GlStateManager.DisableCull();
        s_model.Draw(block is WallHangingSignBlock,
            block is CeilingHangingSignBlock && state.GetValue(CeilingHangingSignBlock.Attached));
        GlStateManager.EnableCull();
        GlStateManager.PopMatrix();
        if (breakProgress < 0)
            DrawText(renderer, sign);
        GlStateManager.PopMatrix();
    }

    private static void DrawText(SignRenderer renderer, SignBlockEntity sign)
    {
        Font font = renderer.GetFont();
        int color = (int)(Minecraft.GetInstance().GetColourTable().GetColour(MinecraftColour.SignText) | Solid);
        bool isHidden = !sign.Verified || sign.Censored ||
                        ConsoleMinecraftApp.Instance.HidesText(sign.CreatedPlayer, sign.CreatedByHostPlayer);
        GlStateManager.Translatef(0.0f, TextHeight, TextDepth);
        GlStateManager.Scalef(TextScale, -TextScale, TextScale);
        GlStateManager.Normal3f(0.0f, 0.0f, -TextScale);
        GlStateManager.DepthMask(false);
        GlStateManager.DisableLighting();
        for (int line = 0; line < LineCount; ++line)
        {
            string text = sign.Messages[line];
            if (text.Length == 0)
                continue;
            if (isHidden)
                renderer.CensorString(ref text);
            DrawLine(font, line == sign.SelectedLine ? "> " + text + " <" : text, line, color);
        }

        GlStateManager.EnableLighting();
        GlStateManager.DepthMask(true);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }

    private static void DrawLine(Font font, string text, int line, int color)
    {
        int width = font.Width(text);
        float fit = MathF.Min(1.0f, WidestLine / (float)Math.Max(width, 1));
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, (line - LineCount / 2) * LineHeight, 0.0f);
        GlStateManager.Scalef(fit, 1.0f, 1.0f);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        font.DrawNoBeginEndBuilder(text, -width / 2, 0, color);
        builder.End();
        GlStateManager.PopMatrix();
    }
}

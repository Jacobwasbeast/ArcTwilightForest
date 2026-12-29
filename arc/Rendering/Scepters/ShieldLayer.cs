using System;
using ArcTwilightForest.Rendering.Critters;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Scepters;

internal sealed class ShieldLayer : RenderLayer
{
    private const float FullTurn = 360.0f;
    private const float DegreesPerRadian = 180.0f / MathF.PI;
    private const float TurnTicks = -5.0f;
    private const float SwayTicks = 5.0f;
    private const float Sway = 0.25f;
    private const float Distance = 0.7f;
    private const float Depth = 0.0625f;
    private const float Middle = 0.46875f;
    private const int IconSize = 16;

    private static readonly ResourceLocation s_frame = new(TwilightForestMod.Id, "item/lich_shield_frame");
    private static readonly ResourceLocation s_fill = new(TwilightForestMod.Id, "item/lich_shield_fill");

    private readonly LivingEntityRenderer _renderer;
    private readonly Func<LivingEntity, int> _count;

    internal ShieldLayer(LivingEntityRenderer renderer, Func<LivingEntity, int> count)
    {
        _renderer = renderer;
        _count = count;
    }

    public override bool ColorsOnDamage() => false;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        int count = _count(entity);
        if (count <= 0)
            return;
        float age = entity.TickCount + partialTicks;
        GlowingPass.Begin(1.0f);
        for (int i = 0; i < count; ++i)
        {
            GlStateManager.PushMatrix();
            GlStateManager.Rotatef(FullTurn / 2.0f + MathF.Cos(age / SwayTicks) * Sway * DegreesPerRadian, 0.0f, 0.0f,
                1.0f);
            GlStateManager.Rotatef(age / TurnTicks * DegreesPerRadian + i * FullTurn / count, 0.0f, 1.0f, 0.0f);
            GlStateManager.Rotatef(MathF.Sin(age / SwayTicks) * Sway * DegreesPerRadian, 1.0f, 0.0f, 0.0f);
            GlStateManager.Translatef(0.5f, -0.65f, -0.5f - Distance + Middle);
            GlStateManager.Rotatef(FullTurn / 2.0f, 0.0f, 1.0f, 0.0f);
            DrawIcon(s_frame);
            DrawIcon(s_fill);
            GlStateManager.PopMatrix();
        }

        GlowingPass.End(entity);
    }

    private void DrawIcon(ResourceLocation texture)
    {
        _renderer.BindTexture(texture);
        Minecraft.GetInstance().ItemInHandRenderer.RenderItem3D(Tesselator.GetInstance(), 0.0f, 0.0f, 1.0f, 1.0f,
            IconSize, IconSize, Depth, ItemRenderMode.ItemRenderMode3D);
    }
}

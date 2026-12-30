using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class MinoshroomCapsLayer : RenderLayer
{
    private const float Unit = 0.0625f;
    private const float QuarterTurn = 90.0f;
    private const float Spin = 42.0f;
    private const float HeadSpin = 12.0f;

    private readonly MinoshroomRenderer _renderer;
    private readonly MinoshroomModel _model;

    internal MinoshroomCapsLayer(MinoshroomRenderer renderer, MinoshroomModel model)
    {
        _renderer = renderer;
        _model = model;
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity.IsInvisible())
            return;
        _renderer.BindTexture(Textures.BlocksLocation);
        GlStateManager.EnableCull();
        GlStateManager.CullFace(0);
        DrawBackCaps();
        DrawHeadCap();
        GlStateManager.CullFace(1);
        GlStateManager.DisableCull();
    }

    public override bool ColorsOnDamage() => true;

    private void DrawBackCaps()
    {
        GlStateManager.PushMatrix();
        _model.Torso.TranslateTo(Unit);
        GlStateManager.Rotatef(-QuarterTurn, 1.0f, 0.0f, 0.0f);
        GlStateManager.Scalef(1.0f, -1.0f, 1.0f);
        GlStateManager.Translatef(0.2f, 0.65f, 0.25f);
        GlStateManager.PushMatrix();
        DrawCap(Spin);
        GlStateManager.PopMatrix();
        GlStateManager.Translatef(0.0f, 0.0f, 0.5f);
        GlStateManager.Rotatef(Spin, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.35f, 0.0f, -0.9f);
        DrawCap(Spin);
        GlStateManager.PopMatrix();
    }

    private void DrawHeadCap()
    {
        GlStateManager.PushMatrix();
        _model.Head.TranslateTo(Unit);
        GlStateManager.Scalef(1.0f, -1.0f, 1.0f);
        GlStateManager.Translatef(0.0f, 0.9f, 0.05f);
        DrawCap(HeadSpin);
        GlStateManager.PopMatrix();
    }

    private static void DrawCap(float spin)
    {
        GlStateManager.Rotatef(spin, 0.0f, 1.0f, 0.0f);
        Minecraft.GetInstance().BlockRenderer.RenderSingleBlock(Blocks.RedMushroom.DefaultBlockState, 1.0f, 1.0f,
            true);
    }
}

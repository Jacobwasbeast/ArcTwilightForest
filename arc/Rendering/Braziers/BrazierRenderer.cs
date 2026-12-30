using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Braziers;
using ArcTwilightForest.Rendering.Critters;
using ArcTwilightForest.Rendering.Drawing;
using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Braziers;

internal sealed class BrazierRenderer : BlockEntityRenderer
{
    private const float HalfTurn = 180.0f;
    private const float FlameHeight = 1.6f;
    private const float FlameSize = 0.35f;
    private const float FlameTurn = 45.0f;

    private static readonly ResourceLocation s_unlit = MobTextures.Find("brazier/brazier");
    private static readonly ResourceLocation s_lit = MobTextures.Find("brazier/brazier_lit");
    private static readonly ResourceLocation s_glow = MobTextures.Find("brazier/brazier_overlay");
    private static readonly DrawnModel s_flame = new("block/brazier_flame");

    private readonly BrazierModel _model = new();

    internal static void Register()
    {
        ModelLoadingRegistry.Register(s_flame.Request);
        var renderer = new BrazierRenderer();
        BlockEntityRendererRegistry.Instance.Register(TwilightBraziers.Type, dispatcher => renderer);
        DrawnItems.Register(TwilightBraziers.Brazier, (items, stack, holder, transform, alpha, leftHand) =>
        {
            renderer.Draw(BrazierLight.Off, 0.0f, 0.0f, 0.0f);
            Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        });
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is BrazierBlock && !BrazierBlock.IsTop(state))
            Draw(state.GetValue(BrazierLight.Property), (float)x, (float)y, (float)z);
    }

    private void Draw(BrazierLight light, float x, float y, float z)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 1.5f, z + 0.5f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 0.0f, 1.0f);
        DrawModel(light.IsLit ? s_lit : s_unlit);
        if (light.IsLit)
        {
            GlowingPass.Begin(1.0f);
            DrawModel(s_glow);
            GlowingPass.End(null);
        }

        GlStateManager.PopMatrix();
        if (light.IsLit)
            DrawFlame(light, x, y, z);
    }

    private void DrawModel(ResourceLocation texture)
    {
        Minecraft.GetInstance().Textures.BindTexture(texture);
        _model.Draw();
    }

    private static void DrawFlame(BrazierLight light, float x, float y, float z)
    {
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + FlameHeight, z + 0.5f);
        GlStateManager.Rotatef(FlameTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(FlameSize, FlameSize * light.Flame, FlameSize);
        GlStateManager.Translatef(-0.5f, 0.0f, -0.5f);
        GlowingPass.Begin(1.0f);
        s_flame.Draw();
        GlowingPass.End(null);
        GlStateManager.PopMatrix();
    }
}

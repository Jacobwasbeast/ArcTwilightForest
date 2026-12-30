using Arc.Api.Client.Rendering;
using ArcTwilightForest.Caskets;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Caskets;

internal static class CasketRendering
{
    private const float HalfTurn = 180.0f;

    internal static void Register()
    {
        var model = new CasketModel();
        BlockEntityRendererRegistry.Instance.Register(TwilightCaskets.Type, dispatcher => new CasketRenderer(model));
        DrawnItems.Register(TwilightCaskets.SkullChest, (renderer, stack, holder, transform, alpha, leftHand) =>
            DrawItem(model, CasketModel.SkullChest));
        DrawnItems.Register(TwilightCaskets.Keepsake, (renderer, stack, holder, transform, alpha, leftHand) =>
            DrawItem(model, CasketModel.Keepsakes[KeepsakeCasketBlock.GetWear(stack)]));
    }

    internal static void Turn(Direction facing)
    {
        GlStateManager.Translatef(0.5f, 0.0f, 0.5f);
        GlStateManager.Rotatef(HalfTurn - facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 0.0f, 1.0f);
    }

    private static void DrawItem(CasketModel model, ResourceLocation texture)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        GlStateManager.PushMatrix();
        Turn(Direction.North);
        minecraft.Textures.BindTexture(texture);
        model.Draw(0.0f, true);
        minecraft.Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.PopMatrix();
    }
}

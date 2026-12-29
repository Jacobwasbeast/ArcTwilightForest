using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Scepters;

internal sealed class TwilightBoltRenderer : EntityRenderer
{
    private const float HalfSize = 0.25f;
    private const float FullLight = 240.0f;
    private const float HalfTurn = 180.0f;

    private static readonly ResourceLocation s_texture = new(TwilightForestMod.Id, "particle/twilight_orb");

    internal TwilightBoltRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + entity.BbHeight / 2.0f, (float)z);
        GlStateManager.Rotatef(HalfTurn - Dispatcher.CameraYRot, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(-Dispatcher.CameraXRot, 1.0f, 0.0f, 0.0f);
        BindTexture(s_texture);
        GlStateManager.DisableLighting();
        GlStateManager.MultiTexCoord2f(FullLight, FullLight);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Tesselator tesselator = Tesselator.GetInstance();
        BufferBuilder builder = tesselator.Builder;
        builder.Begin();
        builder.SetNormal(0.0f, 1.0f, 0.0f);
        builder.VertexUV(-HalfSize, -HalfSize, 0.0f, 0.0f, 1.0f);
        builder.VertexUV(HalfSize, -HalfSize, 0.0f, 1.0f, 1.0f);
        builder.VertexUV(HalfSize, HalfSize, 0.0f, 1.0f, 0.0f);
        builder.VertexUV(-HalfSize, HalfSize, 0.0f, 0.0f, 0.0f);
        tesselator.End();
        GlStateManager.EnableLighting();
        GlStateManager.PopMatrix();
    }
}

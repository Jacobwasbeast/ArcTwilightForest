using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class OrbRenderer : EntityRenderer
{
    private const float HalfSize = 0.25f;
    private const float FullLight = 240.0f;
    private const float HalfTurn = 180.0f;

    private const float PulseWidth = 0.4f;
    private const float PulseHeight = 0.1f;

    private readonly ResourceLocation _texture;
    private readonly bool _isPulsing;

    internal OrbRenderer(EntityRenderDispatcher dispatcher, ResourceLocation texture, bool isPulsing)
        : base(dispatcher)
    {
        _texture = texture;
        _isPulsing = isPulsing;
    }

    internal static ResourceLocation Twilight { get; } = new(TwilightForestMod.Id, "particle/twilight_orb");

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + entity.BbHeight / 2.0f, (float)z);
        GlStateManager.Rotatef(HalfTurn - Dispatcher.CameraYRot, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(-Dispatcher.CameraXRot, 1.0f, 0.0f, 0.0f);
        if (_isPulsing)
            Pulse(entity.TickCount + partialTick);
        BindTexture(_texture);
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

    private static void Pulse(float age)
    {
        float wave = (Mth.Sin(age) + 1.0f) * 0.5f;
        float swell = wave * wave * wave * wave;
        float width = 1.0f + swell * PulseWidth;
        GlStateManager.Scalef(width, 1.0f + swell * PulseHeight, width);
    }
}

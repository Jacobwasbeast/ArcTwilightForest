using ArcTwilightForest.Mobs.Bosses.HydraLair;
using ArcTwilightForest.Rendering.Mobs;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class HydraMortarRenderer : EntityRenderer
{
    private const float Texel = 0.0625f;
    private const float SwellTicks = 10.0f;
    private const float Swell = 0.3f;
    private const int BlinkTicks = 5;
    private const float LongestFuse = 100.0f;
    private const float BlinkOpacity = 0.8f;

    private static readonly ResourceLocation s_texture = MobTextures.Find("hydramortar");

    private readonly HydraMortarModel _model = new();

    internal HydraMortarRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher) => ShadowRadius = 0.5f;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        var mortar = (HydraMortar)entity;
        float left = mortar.Fuse - partialTick + 1.0f;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        float size = 1.0f;
        if (left < SwellTicks)
        {
            float growth = Mth.Clamp(1.0f - left / SwellTicks, 0.0f, 1.0f);
            size += growth * growth * growth * growth * Swell;
        }

        GlStateManager.Scalef(size, size, size);
        BindTexture(s_texture);
        bool isWhite = mortar.Fuse / BlinkTicks % 2 == 0;
        if (isWhite)
            C4JRender.Instance.StateSetLerpColour(1.0f, 1.0f, 1.0f,
                Mth.Clamp((1.0f - left / LongestFuse) * BlinkOpacity, 0.0f, 1.0f));
        _model.Render(entity, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, Texel, true);
        if (isWhite)
            C4JRender.Instance.StateSetLerpColour(0.0f, 0.0f, 0.0f, 0.0f);
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }
}

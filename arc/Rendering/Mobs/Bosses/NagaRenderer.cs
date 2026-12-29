using ArcTwilightForest.Mobs.Bosses.Snake;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class NagaRenderer : ForestMobRenderer
{
    private const float Shadow = 1.45f;
    private const float HeadScale = 2.01f;
    private const float SegmentScale = 2.0f;
    private const float SegmentDrop = -1.25f;
    private const float ModelTop = -1.501f;
    private const float Texel = 0.0625f;

    private static readonly ResourceLocation s_charging = MobTextures.Find("nagahead_charging");
    private static readonly ResourceLocation s_dazed = MobTextures.Find("nagahead_dazed");
    private static readonly ResourceLocation s_segment = MobTextures.Find("nagasegment");

    internal NagaRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new NagaModel(), Shadow,
        new MobTextures("nagahead"))
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity)
    {
        var naga = (Naga)entity;
        if (naga.IsDazed)
            return s_dazed;
        return naga.IsCharging || !naga.IsAlive() ? s_charging : base.GetTextureLocation(entity);
    }

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        bool isDazed = ((Naga)entity).IsDazed;
        GlStateManager.Scalef(HeadScale, HeadScale, HeadScale);
        GlStateManager.Translatef(0.0f, isDazed ? 1.075f : 0.75f, isDazed ? 0.175f : 0.0f);
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        base.Render(entity, x, y, z, yaw, partialTick);
        var naga = (Naga)entity;
        BindTexture(s_segment);
        bool isTinted = SetupOverlayColor(naga, partialTick);
        foreach (NagaSegment segment in naga.Segments)
            if (segment.IsActive)
                RenderSegment(naga, segment, x, y, z, partialTick);
        if (isTinted)
            TeardownOverlayColor();
    }

    private void RenderSegment(Naga naga, NagaSegment segment, double x, double y, double z, float partialTick)
    {
        GlStateManager.PushMatrix();
        double left = Way(segment.Xo, segment.X, partialTick) - Way(naga.Xo, naga.X, partialTick);
        double up = Way(segment.Yo, segment.Y, partialTick) - Way(naga.Yo, naga.Y, partialTick);
        double ahead = Way(segment.Zo, segment.Z, partialTick) - Way(naga.Zo, naga.Z, partialTick);
        GlStateManager.Translatef((float)(x + left), (float)(y + up), (float)(z + ahead));
        GlStateManager.Rotatef(Mth.Lerp(partialTick, segment.YRotO, segment.YRot), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(segment.XRot, 1.0f, 0.0f, 0.0f);
        GlStateManager.Scalef(SegmentScale, SegmentScale, SegmentScale);
        GlStateManager.Translatef(0.0f, SegmentDrop, 0.0f);
        GlStateManager.EnableRescaleNormal();
        GlStateManager.Scalef(-1.0f, -1.0f, 1.0f);
        GlStateManager.Translatef(0.0f, ModelTop, 0.0f);
        GetModel().Render(naga, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, Texel, true);
        GlStateManager.PopMatrix();
    }

    private static double Way(double from, double to, float partialTick) => from + (to - from) * partialTick;
}

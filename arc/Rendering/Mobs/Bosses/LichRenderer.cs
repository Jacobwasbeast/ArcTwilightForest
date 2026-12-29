using System;
using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Rendering.Scepters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class LichRenderer : ForestHumanoidRenderer
{
    private const float Shadow = 0.6f;
    private const float Size = 1.125f;
    private const float ShadowShade = 0.333f;
    private const float ShadowOpacity = 0.5f;
    private const float CrownDrop = 1.8f;
    private const double Shake = 0.01;

    internal LichRenderer(EntityRenderDispatcher dispatcher)
        : base(dispatcher, new LichModel(), Shadow, "twilightlich64")
    {
        AddLayer(new ShieldLayer(this, entity => ((Lich)entity).IsVanished ? 0 : ((Lich)entity).Shields));
        AddLayer(new LichEyesLayer(this));
    }

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Scalef(Size, Size, Size);

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        var lich = (Lich)entity;
        ShadowRadius = lich.IsShadow || lich.DeathTime > LichDeath.CrownFall ? 0.0f : Shadow;
        if (lich.DeathTime > LichDeath.CrownFall)
        {
            float fall = Math.Min((lich.DeathTime - LichDeath.CrownFall + partialTick) /
                                  (LichDeath.CrownLanded - LichDeath.CrownFall), 1.0f);
            y -= CrownDrop * Size * fall * fall * fall;
        }
        else if (lich.DeathTime > 0)
        {
            float time = lich.DeathTime + partialTick;
            x += Math.Sin(time * time) * Shake;
            z += Math.Cos(time * time) * Shake;
        }

        base.Render(entity, x, y, z, yaw, partialTick);
    }

    public override void RenderModel(LivingEntity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale)
    {
        bool isFaint = ((Lich)entity).IsShadow && !entity.IsInvisible();
        if (isFaint)
            Translucency.Begin(ShadowShade, ShadowOpacity);
        base.RenderModel(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale);
        if (isFaint)
            Translucency.End();
    }
}

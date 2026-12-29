using ArcTwilightForest.Mobs.Bosses.Necromancy;
using ArcTwilightForest.Rendering.Critters;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class LichEyesLayer : RenderLayer
{
    private static readonly ResourceLocation s_eyes = MobTextures.Find("twilightlich64_eyes");

    private readonly LichRenderer _renderer;

    internal LichEyesLayer(LichRenderer renderer) => _renderer = renderer;

    public override bool ColorsOnDamage() => false;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (!((Lich)entity).IsShadow || entity.IsInvisible())
            return;
        _renderer.BindTexture(s_eyes);
        GlowingPass.Begin(1.0f);
        _renderer.GetModel().Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale,
            useDisplayList);
        GlowingPass.End(entity);
    }
}

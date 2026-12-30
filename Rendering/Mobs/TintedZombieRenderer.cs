using System;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Models.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class TintedZombieRenderer : HumanoidMobRenderer
{
    private const float Shadow = 0.5f;

    private static readonly ResourceLocation s_texture = new(TextureName.MobZombie);

    private readonly Func<LivingEntity, float> _tint;

    internal TintedZombieRenderer(EntityRenderDispatcher dispatcher, Func<LivingEntity, float> tint)
        : base(dispatcher, new ZombieModel(), Shadow)
    {
        _tint = tint;
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;

    public override Model CreateModel(ModelDefinition definition) => new ZombieModel(definition);

    public override void RenderModel(LivingEntity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale)
    {
        float tint = _tint(entity);
        GlStateManager.Color4f(tint, 1.0f, tint, 1.0f);
        base.RenderModel(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }
}

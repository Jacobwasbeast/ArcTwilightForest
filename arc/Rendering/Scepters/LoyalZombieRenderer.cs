using ConsolesForever.Client.Models;
using ConsolesForever.Client.Models.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Scepters;

internal sealed class LoyalZombieRenderer : HumanoidMobRenderer
{
    private const float Shadow = 0.5f;
    private const float Tint = 0.25f;

    private static readonly ResourceLocation s_texture = new(TextureName.MobZombie);

    internal LoyalZombieRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new ZombieModel(), Shadow)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;

    public override Model CreateModel(ModelDefinition definition) => new ZombieModel(definition);

    public override void RenderModel(LivingEntity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale)
    {
        GlStateManager.Color4f(Tint, 1.0f, Tint, 1.0f);
        base.RenderModel(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }
}

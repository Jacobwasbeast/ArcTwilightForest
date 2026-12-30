using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class HelmetCrabRenderer : MobRenderer
{
    private const float Shadow = 0.625f;

    private static readonly ResourceLocation s_texture = MobTextures.Find("helmetcrab");
    private static readonly ResourceLocation s_blueTexture = MobTextures.Find("helmetcrabblue");

    internal HelmetCrabRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new HelmetCrabModel(), Shadow)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity) =>
        ((HelmetCrab)entity).IsBlue ? s_blueTexture : s_texture;

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;
}

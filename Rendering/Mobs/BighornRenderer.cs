using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Animals;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class BighornRenderer : SheepRenderer
{
    private static readonly ResourceLocation s_texture = MobTextures.Find("bighorn");

    internal BighornRenderer(EntityRenderDispatcher dispatcher, float shadow) : base(dispatcher, null, null, shadow)
    {
        Model = new BighornModel();
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;
}

using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal class ForestMobRenderer : MobRenderer
{
    private readonly MobTextures _textures;

    internal ForestMobRenderer(EntityRenderDispatcher dispatcher, Model model, float shadow, MobTextures textures) :
        base(dispatcher, model, shadow)
    {
        _textures = textures;
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => _textures.Get(entity);
}

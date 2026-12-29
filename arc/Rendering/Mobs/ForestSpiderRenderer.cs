using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Monsters;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class ForestSpiderRenderer : SpiderRenderer
{
    private readonly ResourceLocation _texture;
    private readonly float _size;

    internal ForestSpiderRenderer(EntityRenderDispatcher dispatcher, float shadow, string texture, float size) :
        base(dispatcher)
    {
        ShadowRadius = shadow;
        _texture = MobTextures.Find(texture);
        _size = size;
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => _texture;

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Scalef(_size, _size, _size);
}

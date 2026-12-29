using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Tome;

internal sealed class DeathTomeRenderer : MobRenderer
{
    private const float Shadow = 0.3f;

    private static readonly ResourceLocation s_texture = new(TextureName.ItemBook);

    internal DeathTomeRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new DeathTomeModel(), Shadow)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;
}

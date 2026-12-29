using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Monsters;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Tower;

internal sealed class TowerwoodBorerRenderer : SilverfishRenderer
{
    private static readonly ResourceLocation s_texture = MobTextures.Find("towertermite");

    internal TowerwoodBorerRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;
}

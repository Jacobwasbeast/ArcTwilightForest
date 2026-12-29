using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Monsters;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class MazeSlimeRenderer : SlimeRenderer
{
    private static readonly ResourceLocation s_texture = MobTextures.Find("mazeslime");

    internal MazeSlimeRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;
}

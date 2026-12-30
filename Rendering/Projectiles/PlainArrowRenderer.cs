using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class PlainArrowRenderer : ArrowRenderer
{
    private static readonly ResourceLocation s_texture = new(TextureName.ItemArrows);

    internal PlainArrowRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;
}

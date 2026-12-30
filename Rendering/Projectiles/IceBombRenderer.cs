using ConsolesForever.Blocks;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class IceBombRenderer : EntityRenderer
{
    private readonly ItemRenderer _items;
    private readonly ItemInstance _ice = new(Blocks.PackedIce);

    internal IceBombRenderer(EntityRenderDispatcher dispatcher, ItemRenderer items) : base(dispatcher)
    {
        _items = items;
        ShadowRadius = 0.5f;
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + 0.5f, (float)z);
        BindTexture(Textures.BlocksLocation);
        _items.RenderStatic(_ice, null, TransformType.None, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}

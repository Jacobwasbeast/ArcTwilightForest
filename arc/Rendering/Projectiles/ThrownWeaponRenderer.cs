using ArcTwilightForest.Gear;
using ArcTwilightForest.Mobs.Bosses.Stronghold;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class ThrownWeaponRenderer : EntityRenderer
{
    private const float Size = 1.25f;
    private const float Spin = 10.0f;
    private const float QuarterTurn = 90.0f;

    private readonly ItemRenderer _items;
    private readonly ItemInstance _axe = new(KnightArms.Axe);
    private readonly ItemInstance _pickaxe = new(TwilightGear.KnightmetalPickaxe);

    internal ThrownWeaponRenderer(EntityRenderDispatcher dispatcher, ItemRenderer items) : base(dispatcher) =>
        _items = items;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Scalef(Size, Size, Size);
        GlStateManager.Rotatef(yaw + QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef((entity.TickCount + partialTick) * Spin, 0.0f, 0.0f, 1.0f);
        GlStateManager.Translatef(-0.5f, -0.25f, 0.0f);
        BindTexture(Textures.BlocksLocation);
        _items.RenderStatic(((ThrownWeapon)entity).IsPickaxe ? _pickaxe : _axe, null, TransformType.Ground, 1.0f, false,
            null);
        GlStateManager.PopMatrix();
    }
}

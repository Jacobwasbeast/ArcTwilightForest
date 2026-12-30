using Arc.Api.Client.Rendering;
using Arc.Api.Tags;
using ArcTwilightForest.Racks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcTwilightForest.Rendering.Racks;

internal sealed class DryingRackRenderer : BlockEntityRenderer
{
    private const float Reach = 0.4f;
    private const float FlatHeight = 0.45f;
    private const float LowHeight = 0.325f;
    private const float BannerDrop = 0.4f;
    private const float ShieldDrop = 0.1f;
    private const float Scale = 0.99f;

    private static readonly Tag<Item> s_low = TagRegistry.Item(TwilightRegistry.Id("lower_on_drying_rack"));

    internal static void Register() =>
        BlockEntityRendererRegistry.Instance.Register(TwilightRacks.Type, dispatcher => new DryingRackRenderer());

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var rack = (DryingRackBlockEntity)blockEntity;
        ItemInstance hung = rack.GetItem(0);
        if (hung.IsEmpty())
            return;
        Direction facing = rack.Level.GetBlockState(rack.GetBlockPos()).GetValue(DryingRackBlock.Facing);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f + Reach * facing.StepX, (float)y + FindHeight(hung),
            (float)z + 0.5f + Reach * facing.StepZ);
        GlStateManager.Scalef(Scale, Scale, Scale);
        GlStateManager.Rotatef(-facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(hung, null, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }

    private static float FindHeight(ItemInstance stack)
    {
        Item item = stack.GetItem();
        float height = item is BlockItem ? 0.5f : s_low.Contains(item) ? LowHeight : FlatHeight;
        if (BannerItem.IsBanner(item))
            height -= BannerDrop;
        return item is ShieldItem ? height - ShieldDrop : height;
    }
}

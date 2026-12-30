using ArcTwilightForest.Gear;
using ArcTwilightForest.Giants;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal static class GiantOutline
{
    private static readonly AABB s_box =
        AABB.NewPermanent(0.0, 0.0, 0.0, GiantBlock.Size, GiantBlock.Size, GiantBlock.Size);

    internal static bool IsHandy(Player player)
    {
        Item held = player.GetMainHandItem().GetItem();
        return held is GiantPickaxeItem || held is BlockItem item && item.Block is GiantBlock;
    }

    internal static AABB At(BlockPos pos) => s_box.Move(GiantBlock.GetPart(pos, 0));
}

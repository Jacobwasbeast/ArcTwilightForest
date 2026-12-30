using System.Collections.Generic;
using System.Globalization;
using ArcTwilightForest.Notices;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Paintings;

public sealed class MagicPaintingItem : Item
{
    private const string NameKey = "MagicPainting";
    private const string Texts = "magic_painting.twilightforest.";
    private const int PixelsPerBlock = 16;

    internal static ItemInstance Create(PaintingArt art)
    {
        var stack = new ItemInstance(TwilightPaintings.Item) { Tag = new CompoundTag() };
        stack.Tag.PutString(NameKey, art.Name);
        return stack;
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsHang;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance stack = player.GetItemInHand(hand);
        BlockPos at = pos.Relative(direction);
        if (direction.Axis == DirectionAxis.Y || !player.MayUseItemAt(at, direction, stack))
            return InteractionResult.Fail;
        var painting = new MagicPaintingEntity(level, at);
        int art = FindArt(stack);
        if (art >= 0 ? !painting.TryHang(direction, art) : !painting.TryHangLargest(direction))
            return simulate ? InteractionResult.Fail : InteractionResult.Success;
        if (simulate)
            return InteractionResult.Success;
        if (!level.IsClientSide)
        {
            if (!level.AddEntity(painting))
                return InteractionResult.Fail;
            painting.PlayPlacementSound();
        }

        stack.Shrink(1);
        return InteractionResult.Success;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        int index = FindArt(itemInstance);
        if (index < 0)
            return;
        PaintingArt art = PaintingArts.All[index];
        HoverLines.AddPlain(lines, L10N.GetString(Texts + art.Name + ".title"));
        HoverLines.AddPlain(lines, L10N.GetString(Texts + art.Name + ".author"));
        HoverLines.AddPlain(lines, (art.Width / PixelsPerBlock).ToString(CultureInfo.InvariantCulture) + "x" +
                                   (art.Height / PixelsPerBlock).ToString(CultureInfo.InvariantCulture));
    }

    private static int FindArt(ItemInstance stack) =>
        stack.Tag == null ? -1 : PaintingArts.Find(stack.Tag.GetString(NameKey));
}

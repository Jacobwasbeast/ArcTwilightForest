using System.Collections.Generic;
using System.Globalization;
using ArcTwilightForest.Building;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Candles;

public sealed class SkullCandleItem : FloorOrWallItem
{
    private const string OneKey = "item.twilightforest.skull_candle.desc";
    private const string ManyKey = "item.twilightforest.skull_candle.desc.multiple";

    internal SkullCandleItem(SkullKind kind) : base(kind.Floor, kind.Wall)
    {
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        int count = SkullCandles.GetCount(itemInstance);
        HoverLines.AddPlain(lines, HoverLines.Fill(count > 1 ? ManyKey : OneKey,
            count.ToString(CultureInfo.InvariantCulture), SkullCandles.GetColour(itemInstance).Title));
    }

    private protected override BlockState Adjust(BlockState state, ItemInstance held) =>
        state.SetValue(SkullCandleBlock.Candles, SkullCandles.GetCount(held));

    private protected override void Finish(Level level, BlockPos pos, ItemInstance held)
    {
        if (level.GetBlockEntity(pos) is SkullCandleEntity candle)
            candle.Colour = SkullCandles.GetColour(held);
        CandlePlacing.PlaySound(level, pos);
    }
}

using ArcTwilightForest.Candles;
using ConsolesForever.Blocks;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Notices;

internal static class UseHint
{
    internal static string For(Block block, BlockTooltipDataHolder data, string hint) =>
        block.TestUse(data.Level, data.BlockPos, data.BlockState, data.Player) ? hint : null;

    internal static string ForCandle(Block block, BlockTooltipDataHolder data) =>
        For(block, data, CandleColour.Of(data.ItemInstance) != null ? StringId.TooltipsPlace : StringId.TooltipsUse);
}

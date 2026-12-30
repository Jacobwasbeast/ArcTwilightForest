using System;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Candles;

internal static class CandelabraCandles
{
    private const string CandlesTag = "Candles";
    private const int Empty = -1;

    internal static CandleColour[] Read(CompoundTag tag)
    {
        var candles = new CandleColour[CandelabraBlock.Places];
        if (tag == null || !tag.Contains(CandlesTag))
            return candles;
        int[] stored = tag.GetIntArray(CandlesTag);
        for (int i = 0; i < Math.Min(stored.Length, candles.Length); ++i)
            candles[i] = stored[i] == Empty ? null : CandleColour.Get(stored[i]);
        return candles;
    }

    internal static void Write(CompoundTag tag, CandleColour[] candles) =>
        tag.PutIntArray(CandlesTag, Array.ConvertAll(candles, candle => candle?.Index ?? Empty));

    internal static CandleColour[] Of(ItemInstance stack) =>
        Read((CompoundTag)stack.GetTagElement(BlockItem.BlockEntityTag));

    internal static ItemInstance MakeItem(CandelabraEntity holder)
    {
        var made = new ItemInstance(TwilightCandles.Candelabra);
        var candles = new CandleColour[CandelabraBlock.Places];
        for (int i = 0; i < candles.Length; ++i)
            candles[i] = holder?.GetCandle(i);
        if (!Array.Exists(candles, candle => candle != null))
            return made;
        var tag = new CompoundTag();
        Write(tag, candles);
        made.AddTagElement(BlockItem.BlockEntityTag, tag);
        return made;
    }
}

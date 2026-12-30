using System;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class RoomLights
{
    internal const int Skeleton = 0;
    internal const int Zombie = 2;
    internal const string PlainCandle = "candle";

    private const int MostCandles = 4;
    private const int Turns = 16;

    internal static void PutCandles(FurnitureSpot spot, string candle, int count)
    {
        if (count > 0)
            spot.Put(TwilightRegistry.FindBlock(candle).DefaultBlockState
                .SetValue(CandleStackBlock.Candles, Math.Min(count, MostCandles)).SetValue(CandleBlock.Lit, true));
    }

    internal static void PutSkull(FurnitureSpot spot, int skull, int turn) =>
        spot.Put(SkullBlock.FromType(skull, false).FloorState(TurnSkull(spot, turn)));

    internal static void PutSkullCandles(FurnitureSpot spot, int skull, int count, int turn)
    {
        if (count > 0)
            spot.Put(SkullKind.All[skull].Floor.DefaultBlockState
                .SetValue(CandleLighting.Property, CandleLighting.Normal)
                .SetValue(SkullCandleBlock.Candles, Math.Min(count, MostCandles))
                .SetValue(SkullBlock.Rotation, TurnSkull(spot, turn)));
    }

    private static int TurnSkull(FurnitureSpot spot, int turn) =>
        QuarterTurns.Between(Direction.South, spot.Facing).Rotate(turn, Turns);
}

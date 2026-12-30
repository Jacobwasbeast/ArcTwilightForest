using ConsolesForever.Blocks.BlockEntities;

namespace ArcTwilightForest.Candles;

public sealed class OminousCandleEntity : BlockEntity
{
    public override ulong GetType() => TwilightCandles.OminousType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new OminousCandleEntity();
        Clone(copy);
        return copy;
    }
}

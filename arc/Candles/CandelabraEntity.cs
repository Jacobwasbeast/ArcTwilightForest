using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Candles;

public sealed class CandelabraEntity : BlockEntity, IBlockEntityClientSerializable
{
    private CandleColour[] _candles = new CandleColour[CandelabraBlock.Places];

    public override ulong GetType() => TwilightCandles.CandelabraType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CandelabraEntity { _candles = (CandleColour[])_candles.Clone() };
        Clone(copy);
        return copy;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => base.Save(ToClientTag(tag));

    public void FromClientTag(CompoundTag tag) => _candles = CandelabraCandles.Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        CandelabraCandles.Write(tag, _candles);
        return tag;
    }

    internal CandleColour GetCandle(int place) => _candles[place];

    internal void SetCandle(int place, CandleColour colour)
    {
        _candles[place] = colour;
        SetChanged();
        if (Level is { IsClientSide: false })
            this.Sync();
    }
}

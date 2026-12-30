using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Candles;

public sealed class SkullCandleEntity : BlockEntity, IBlockEntityClientSerializable
{
    private CandleColour _colour = CandleColour.Get(0);

    internal CandleColour Colour
    {
        get => _colour;
        set
        {
            _colour = value;
            SetChanged();
            if (Level is { IsClientSide: false })
                this.Sync();
        }
    }

    public override ulong GetType() => TwilightCandles.SkullType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SkullCandleEntity { _colour = _colour };
        Clone(copy);
        return copy;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => base.Save(ToClientTag(tag));

    public void FromClientTag(CompoundTag tag) => _colour = SkullCandles.ReadColour(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        SkullCandles.WriteColour(tag, _colour);
        return tag;
    }
}

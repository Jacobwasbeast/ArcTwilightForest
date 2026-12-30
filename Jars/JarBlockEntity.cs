using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Jars;

public class JarBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const int WobbleEvent = 1;
    private const float NodTicks = 7.0f;
    private const float ShakeTicks = 10.0f;

    private Item _lid;
    private long _wobbleStart;

    internal Item Lid
    {
        get => _lid ?? (GetBlock() as JarBlock)?.DefaultLid;
        set => _lid = value;
    }

    internal JarWobble Wobble { get; private set; }

    public override ulong GetType() => TwilightJars.JarType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new JarBlockEntity { _lid = _lid };
        Clone(copy);
        return copy;
    }

    public sealed override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public sealed override CompoundTag Save(CompoundTag tag)
    {
        Write(tag);
        return base.Save(tag);
    }

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return tag;
    }

    public override void SetChanged()
    {
        base.SetChanged();
        if (Level is { IsClientSide: false })
            this.Sync();
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != WobbleEvent)
            return false;
        Wobble = (JarWobble)param;
        _wobbleStart = Level.GetGameTime();
        return true;
    }

    internal void StartWobble(JarWobble wobble) => Level.BlockEvent(Pos, GetBlock(), WobbleEvent, (int)wobble);

    internal float GetWobbleProgress(float partialTicks)
    {
        return (Level.GetGameTime() - _wobbleStart + partialTicks) / (Wobble == JarWobble.Nod ? NodTicks : ShakeTicks);
    }

    internal virtual ItemInstance MakeItem() => JarContents.MakeJar((JarBlock)GetBlock(), Lid);

    protected virtual void Read(CompoundTag tag) => _lid = JarContents.ReadLid(tag);

    protected virtual void Write(CompoundTag tag)
    {
        if (Lid is { } lid)
            JarContents.WriteLid(tag, lid);
    }
}

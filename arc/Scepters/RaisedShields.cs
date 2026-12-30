using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Scepters;

internal sealed class RaisedShields
{
    private const string CountTag = "Shields";
    private const string TimerTag = "Timer";
    private const string PermanentTag = "Permanent";
    private const int LastingTicks = 240;

    private readonly bool _isTemporary;

    private int _timer = LastingTicks;

    internal RaisedShields(int count, bool isTemporary)
    {
        Count = count;
        _isTemporary = isTemporary;
    }

    internal int Count { get; private set; }

    internal static void Save(CompoundTag tag, RaisedShields shields)
    {
        tag.PutInt(CountTag, shields.Count);
        tag.PutInt(TimerTag, shields._timer);
        tag.PutBoolean(PermanentTag, !shields._isTemporary);
    }

    internal static RaisedShields Load(CompoundTag tag) =>
        new(tag.GetInt(CountTag), !tag.GetBoolean(PermanentTag)) { _timer = tag.GetInt(TimerTag) };

    internal static void Write(PacketByteBuf buffer, RaisedShields shields) => buffer.WriteVarInt(shields.Count);

    internal static RaisedShields Read(PacketByteBuf buffer) => new(buffer.ReadVarInt(), true);

    internal bool IsExpiring() => _isTemporary && _timer-- <= 0;

    internal void Lose()
    {
        --Count;
        _timer = LastingTicks;
    }
}

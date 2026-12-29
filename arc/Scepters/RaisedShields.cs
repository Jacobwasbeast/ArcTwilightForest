using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Scepters;

internal sealed class RaisedShields
{
    private const string CountTag = "Shields";
    private const string TimerTag = "Timer";
    private const int LastingTicks = 240;

    private int _timer = LastingTicks;

    internal RaisedShields(int count) => Count = count;

    internal int Count { get; private set; }

    internal static void Save(CompoundTag tag, RaisedShields shields)
    {
        tag.PutInt(CountTag, shields.Count);
        tag.PutInt(TimerTag, shields._timer);
    }

    internal static RaisedShields Load(CompoundTag tag) =>
        new(tag.GetInt(CountTag)) { _timer = tag.GetInt(TimerTag) };

    internal static void Write(PacketByteBuf buffer, RaisedShields shields) => buffer.WriteVarInt(shields.Count);

    internal static RaisedShields Read(PacketByteBuf buffer) => new(buffer.ReadVarInt());

    internal bool IsExpiring() => _timer-- <= 0;

    internal void Lose()
    {
        --Count;
        _timer = LastingTicks;
    }
}

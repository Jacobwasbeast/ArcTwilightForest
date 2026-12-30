using Arc.Api.Attachments;
using Arc.Api.Networking;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Feats;

internal sealed class FeatLog
{
    private static AttachmentType<FeatLog> s_type;

    private readonly bool[] _found = new bool[FeatClue.All.Count];

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<FeatLog>(TwilightRegistry.Id("feats")).InitialValue(() => new FeatLog())
            .Persistent(Save, Load).CopyOnDeath().Synced(Write, Read, AttachmentAudience.Owner).Register();
    }

    internal static FeatLog Of(ServerPlayer player) => player.Attachments().GetOrCreate(s_type);

    internal static bool Has(Player player, FeatClue clue) =>
        player.Attachments().Get(s_type) is { } log && log.Has(clue);

    internal static void Share(ServerPlayer player, FeatLog log) => player.Attachments().Set(s_type, log);

    internal bool Has(FeatClue clue) => _found[clue.Index];

    internal bool Add(FeatClue clue)
    {
        if (_found[clue.Index])
            return false;
        _found[clue.Index] = true;
        return true;
    }

    private static void Save(CompoundTag tag, FeatLog log)
    {
        foreach (FeatClue clue in FeatClue.All)
        {
            if (log.Has(clue))
                tag.PutBoolean(clue.Name, true);
        }
    }

    private static FeatLog Load(CompoundTag tag)
    {
        var log = new FeatLog();
        foreach (FeatClue clue in FeatClue.All)
            log._found[clue.Index] = tag.GetBoolean(clue.Name);
        return log;
    }

    private static void Write(PacketByteBuf buffer, FeatLog log)
    {
        foreach (bool isFound in log._found)
            buffer.WriteBoolean(isFound);
    }

    private static FeatLog Read(PacketByteBuf buffer)
    {
        var log = new FeatLog();
        for (int i = 0; i < log._found.Length; ++i)
            log._found[i] = buffer.ReadBoolean();
        return log;
    }
}

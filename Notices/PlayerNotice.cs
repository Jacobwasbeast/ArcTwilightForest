using System.Globalization;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Notices;

internal static class PlayerNotice
{
    internal static Identifier Phrase { get; } = new(TwilightForestMod.Id, "phrase");
    internal static Identifier Stack { get; } = new(TwilightForestMod.Id, "stack");

    internal static void Tell(Player player, string key, int number) =>
        Tell(player, key, number.ToString(CultureInfo.InvariantCulture));

    internal static void Tell(Player player, string key, params string[] words)
    {
        if (player is not ServerPlayer { Connection: not null } receiver)
            return;
        PacketByteBuf buffer = PacketByteBufs.Create().WriteString(key).WriteVarInt(words.Length);
        foreach (string word in words)
            buffer.WriteString(word);
        ServerPlayNetworking.Send(receiver, Phrase, buffer);
    }

    internal static void Show(Player player, ItemInstance stack)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Stack, PacketByteBufs.Create().WriteItemStack(stack));
    }
}

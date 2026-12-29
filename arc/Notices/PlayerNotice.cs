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

    internal static void Tell(Player player, string key, int number)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Phrase,
                PacketByteBufs.Create().WriteString(key).WriteString(number.ToString(CultureInfo.InvariantCulture)));
    }

    internal static void Show(Player player, ItemInstance stack)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Stack, PacketByteBufs.Create().WriteItemStack(stack));
    }
}

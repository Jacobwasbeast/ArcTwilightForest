using System;
using System.Globalization;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcTwilightForest.Combat;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Notices;

internal static class ClientNotices
{
    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(PlayerNotice.Phrase, (client, handler, buffer, sender) =>
            Show(client, handler, ReadPhrase(buffer)));
        ClientPlayNetworking.RegisterGlobalReceiver(PlayerNotice.Stack, (client, handler, buffer, sender) =>
            Show(client, handler, Describe(buffer.ReadItemStack())));
        ClientPlayNetworking.RegisterGlobalReceiver(DeathNotice.Channel, (client, handler, buffer, sender) =>
            client.Gui.NowPlaying[handler.PlayerId] = buffer.ReadString());
    }

    internal static string Describe(ItemInstance stack)
    {
        return stack.GetHoverName() + " x" + stack.GetCount().ToString(CultureInfo.InvariantCulture);
    }

    private static string ReadPhrase(PacketByteBuf buffer)
    {
        string key = buffer.ReadString();
        var words = new string[buffer.ReadVarInt()];
        for (int i = 0; i < words.Length; ++i)
            words[i] = L10N.GetString(buffer.ReadString());
        return HoverLines.Fill(key, words);
    }

    private static void Show(Minecraft client, ClientPacketListener handler, string message)
    {
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
        {
            if (player != null && player.PacketListener == handler)
                player.DisplayClientMessage(message, true);
        }
    }
}

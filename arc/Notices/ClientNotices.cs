using System;
using System.Globalization;
using Arc.Api.Client.Networking;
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
            Show(client, handler, HoverLines.Fill(buffer.ReadString(), buffer.ReadString())));
        ClientPlayNetworking.RegisterGlobalReceiver(PlayerNotice.Stack, (client, handler, buffer, sender) =>
            Show(client, handler, Describe(buffer.ReadItemStack())));
        ClientPlayNetworking.RegisterGlobalReceiver(DeathNotice.Channel, (client, handler, buffer, sender) =>
            client.Gui.NowPlaying[handler.PlayerId] = buffer.ReadString());
    }

    internal static string Describe(ItemInstance stack)
    {
        return stack.GetHoverName() + " x" + stack.GetCount().ToString(CultureInfo.InvariantCulture);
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

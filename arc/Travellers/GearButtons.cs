using Arc.Api.Networking;
using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Travellers;

internal static class GearButtons
{
    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "gear_button");

    internal static void Register() =>
        ServerPlayNetworking.RegisterGlobalReceiver(Channel, (server, player, handler, buffer, sender) =>
            Answer(player, (GearButton)buffer.ReadByte()));

    private static void Answer(ServerPlayer player, GearButton button)
    {
        switch (button)
        {
            case GearButton.SwapHotbar:
                BeltPocket.Swap(player);
                break;
            case GearButton.ZoomIn:
            case GearButton.ZoomOut:
                Zoom(player, button);
                break;
            case GearButton.CycleMap:
                DisplayCase.CycleMap(player);
                break;
        }
    }

    private static void Zoom(ServerPlayer player, GearButton button)
    {
        if (!TravellersItem.IsWorn(player, TravellersGear.Goggles) && button == GearButton.ZoomIn)
            return;
        player.Level.PlaySound(player, player.X, player.Y, player.Z,
            button == GearButton.ZoomIn ? TwilightSounds.ZoomIn : TwilightSounds.ZoomOut, SoundSource.Players, 1.0f,
            1.0f, TwilightSounds.Range);
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(player))
            if (watcher != player)
                ServerPlayNetworking.Send(watcher, Channel,
                    PacketByteBufs.Create().WriteVarInt(player.Id).WriteByte((byte)button));
    }
}

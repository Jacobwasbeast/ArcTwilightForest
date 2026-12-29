using Arc.Api.Networking;
using Arc.Api.Util;
using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Travellers;

internal static class GearButtons
{
    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "gear_button");

    internal static void Register() =>
        ServerPlayNetworking.RegisterGlobalReceiver(Channel, (server, player, handler, buffer, sender) =>
            Answer(player, (GearButton)buffer.ReadByte()));

    private static void Answer(ServerPlayer player, GearButton button)
    {
        if (button == GearButton.SwapHotbar)
            BeltPocket.Swap(player);
    }
}

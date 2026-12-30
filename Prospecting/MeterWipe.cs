using Arc.Api.Networking;
using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Prospecting;

internal static class MeterWipe
{
    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "wipe_ore_meter");

    internal static void Register() =>
        ServerPlayNetworking.RegisterGlobalReceiver(Channel, (server, player, handler, buffer, sender) => Wipe(player));

    internal static bool CanWipe(Player player) =>
        player.GetMainHandItem().GetItem() is OreMeterItem && OreMeterData.HasMemory(player.GetMainHandItem());

    private static void Wipe(Player player)
    {
        if (!CanWipe(player))
            return;
        ItemInstance meter = player.GetMainHandItem();
        OreMeterData.Wipe(meter);
        OreMeterItem.Play(player.Level, player, TwilightSounds.OreMeterClear);
    }
}

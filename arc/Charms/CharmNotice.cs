using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Charms;

internal static class CharmNotice
{
    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "charm");

    internal static void Send(ServerPlayer player, ItemInstance charm, SoundEvent sound)
    {
        player.Level.PlaySound(null, player.X, player.Y, player.Z, sound, SoundSource.Players, Volume, 1.0f,
            Sounds.TwilightSounds.Range);
        if (player.Connection != null)
            ServerPlayNetworking.Send(player, Channel, PacketByteBufs.Create().WriteItemStack(charm));
    }

    private const float Volume = 1.5f;
}

using Arc.Api.Client.Networking;
using ArcTwilightForest.MagicWood;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.MagicWood;

internal static class BiomeChangeView
{
    private const int BlendReach = 1;

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(BiomeChange.Channel, (client, handler, buffer, sender) =>
        {
            int x = buffer.ReadVarInt();
            int z = buffer.ReadVarInt();
            int biome = buffer.ReadVarInt();
            foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            {
                if (player == null || player.PacketListener != handler)
                    continue;
                Show(player.Level, new BlockPos(x, 0, z), biome);
                return;
            }
        });
    }

    private static void Show(Level level, BlockPos corner, int biome)
    {
        if (!level.HasChunkAt(corner))
            return;
        BiomeChange.Apply(level, corner, biome);
        level.SetBlocksDirty(corner.Offset(-BlendReach, 0, -BlendReach),
            corner.Offset(BiomeChange.CellSize + BlendReach, Level.MaxBuildHeight - 1,
                BiomeChange.CellSize + BlendReach));
    }
}

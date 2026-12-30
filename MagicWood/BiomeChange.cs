using Arc.Api.Networking;
using Arc.Api.Util;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.MagicWood;

internal static class BiomeChange
{
    internal const int CellSize = 4;
    private const int ChunkMask = 15;
    private const int RowShift = 4;

    internal static Identifier Channel { get; } = new(TwilightForestMod.Id, "biome_change");

    internal static bool Enchant(Level level, BlockPos pos)
    {
        int target = TwilightBiomes.Get(ForestBiome.EnchantedForest).Id;
        if (level is not ServerLevel server || !level.HasChunkAt(pos) || level.GetBiome(pos).Id == target)
            return false;
        var corner = new BlockPos(pos.X & ~(CellSize - 1), 0, pos.Z & ~(CellSize - 1));
        Apply(level, corner, target);
        level.GetChunkAt(corner).SetUnsaved(true);
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(server, corner))
        {
            if (watcher.Connection != null)
                ServerPlayNetworking.Send(watcher, Channel, PacketByteBufs.Create().WriteVarInt(corner.X)
                    .WriteVarInt(corner.Z).WriteVarInt(target));
        }

        return true;
    }

    internal static void Apply(Level level, BlockPos corner, int biome)
    {
        byte[] biomes = level.GetChunkAt(corner).Biomes;
        for (int x = 0; x < CellSize; ++x)
        {
            for (int z = 0; z < CellSize; ++z)
                biomes[((corner.Z + z) & ChunkMask) << RowShift | (corner.X + x) & ChunkMask] = (byte)biome;
        }
    }
}

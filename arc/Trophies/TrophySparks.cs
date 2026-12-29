using ArcTwilightForest.Frost;
using ArcTwilightForest.Scepters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trophies;

internal static class TrophySparks
{
    private const int Many = 20;
    private const int Some = 10;
    private const int Few = 5;
    private const double Reach = 5.0;
    private const double Drift = 0.02;

    internal static void Crit(ServerLevel level, BlockPos pos)
    {
        Random random = level.Random;
        for (int i = 0; i < Some; ++i)
            Send(level, ParticleType.ParticleCrit, pos.X + random.NextFloat(), pos.Y + 0.25,
                pos.Z + random.NextFloat(), Drift, null);
    }

    internal static void Rage(ServerLevel level, BlockPos pos)
    {
        Random random = level.Random;
        for (int i = 0; i < Few; ++i)
            Send(level, TwilightTrophies.Anger, pos.X + random.NextFloat(), pos.Y + 0.5 + random.NextFloat() * 0.25,
                pos.Z + random.NextFloat(), 0.0, null);
    }

    internal static void Dust(ServerLevel level, BlockPos pos)
    {
        Random random = level.Random;
        BlockState ground = level.GetBlockState(pos.Below());
        if (ground.GetMaterial() == Material.Air)
            return;
        int[] look = { Block.GetStateId(ground) };
        for (int i = 0; i < Some; ++i)
            Send(level, ParticleType.ParticleBlockCrack, pos.X + (random.NextFloat() * 2.0 - 1.0) * Reach,
                pos.Y + 0.1 + random.NextFloat() * 0.3, pos.Z + (random.NextFloat() * 2.0 - 1.0) * Reach, 0.0, look);
    }

    internal static void Shards(ServerLevel level, BlockPos pos)
    {
        Random random = level.Random;
        int[] look = { Item.GetId(TwilightRegistry.FindItem("knightmetal_sword")), 0 };
        for (int i = 0; i < Some; ++i)
            Send(level, ParticleType.ParticleIconCrack, pos.X + random.NextFloat(),
                pos.Y + random.NextFloat() + 0.5 + 0.25 * random.NextGaussian(), pos.Z + random.NextFloat(), 0.0, look);
    }

    internal static void Redstone(ServerLevel level, BlockPos pos) => Mist(level, pos, ParticleType.ParticleRedDust);

    internal static void Sweat(ServerLevel level, BlockPos pos) => Mist(level, pos, ParticleType.ParticleSplash);

    internal static void Snow(ServerLevel level, BlockPos pos)
    {
        Random random = level.Random;
        for (int i = 0; i < Many; ++i)
            Send(level, TwilightFrost.Warning, pos.X - 1.0 + random.NextDouble() * 3.25,
                pos.Y + Reach + random.NextGaussian(), pos.Z - 1.0 + random.NextDouble() * 3.25, 0.0, null);
    }

    internal static void Magic(ServerLevel level, BlockPos pos)
    {
        Random random = level.Random;
        for (int i = 0; i < Some; ++i)
            Send(level, TwilightScepters.Dust, pos.X + random.NextDouble(), pos.Y + random.NextDouble() - 0.5,
                pos.Z + random.NextDouble(), 0.0,
                new[] { MagicDust.Pack(random.NextFloat(), random.NextFloat(), random.NextFloat()) });
    }

    private static void Mist(ServerLevel level, BlockPos pos, ParticleType type)
    {
        Random random = level.Random;
        for (int i = 0; i < Some; ++i)
            Send(level, type, pos.X + random.NextDouble(), pos.Y + random.NextDouble() * 0.5 + 0.5,
                pos.Z + random.NextDouble(), 0.0, null);
    }

    private static void Send(ServerLevel level, ParticleType type, double x, double y, double z, double speed,
        int[] look) => level.SendParticles(type, false, x, y, z, 1, 0.0, 0.0, 0.0, speed, look);
}

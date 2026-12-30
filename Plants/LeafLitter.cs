using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Plants;

internal static class LeafLitter
{
    private const int FallOdds = 50;
    private const int Overhead = 10;
    private const double LayerHeight = 0.125;
    private const float Kick = -0.5f;
    private const float LeastLift = 0.25f;
    private const float ExtraLift = 0.5f;

    internal static ParticleType Leaf { get; private set; }

    internal static void Register() => Leaf = TwilightRegistry.AddParticle("fallen_leaf");

    internal static void Drop(Level level, BlockPos pos, Random random)
    {
        if (random.NextInt(FallOdds) != 0 || !FindCanopy(level, pos, out int height))
            return;
        level.AddParticle(Leaf, pos.X + random.NextFloat(), pos.Y + height - LeastLift, pos.Z + random.NextFloat(),
            0.0, 0.0, 0.0, Array.Empty<int>());
    }

    internal static void Stir(Level level, BlockPos pos, int layers, Entity walker)
    {
        double xa = walker.X - walker.XOld;
        double za = walker.Z - walker.ZOld;
        Random random = level.Random;
        if (level.IsClientSide || xa == 0.0 && za == 0.0 || !random.NextBoolean())
            return;
        level.SendParticles(Leaf, pos.X + random.NextFloat(), pos.Y + LayerHeight * (layers - 1),
            pos.Z + random.NextFloat(), 0, random.NextFloat() * Kick * xa, random.NextFloat() * ExtraLift + LeastLift,
            random.NextFloat() * Kick * za, 1.0, Array.Empty<int>());
    }

    private static bool FindCanopy(Level level, BlockPos pos, out int height)
    {
        for (height = 0; height <= Overhead; ++height)
        {
            if (level.GetBlockState(pos.Above(height)).GetMaterial() == Material.Leaves)
                return true;
        }

        height = Overhead;
        return level.CanSeeSky(pos);
    }
}

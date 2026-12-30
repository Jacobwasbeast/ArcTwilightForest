using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Jets;

internal static class JetSparks
{
    private const int PopCount = 8;
    private const int FlameRate = 2;
    private const int RoarRate = 4;
    private const double FlameRise = 0.5;
    private const double FlameInward = 0.05;
    private const double SmokeRise = 0.25;
    private const double SmokeHeight = 0.95;
    private const double SmokeSwirl = 0.05;
    private const double SmokeTurn = 10.0;
    private static readonly int[] s_none = Array.Empty<int>();

    internal static ParticleType HugeSmoke { get; private set; }
    internal static ParticleType LargeFlame { get; private set; }

    internal static void Register()
    {
        HugeSmoke = TwilightRegistry.AddParticle("huge_smoke");
        LargeFlame = TwilightRegistry.AddParticle("large_flame");
    }

    internal static void Smoke(Level level, BlockPos pos, int ticks)
    {
        level.AddParticle(HugeSmoke, pos.X + 0.5, pos.Y + SmokeHeight, pos.Z + 0.5,
            Math.Cos(ticks / SmokeTurn) * SmokeSwirl, SmokeRise, Math.Sin(ticks / SmokeTurn) * SmokeSwirl, s_none);
    }

    internal static void Pop(Level level, BlockPos pos)
    {
        for (int i = 0; i < PopCount; ++i)
            level.AddParticle(ParticleType.ParticleLava, pos.X + 0.5, pos.Y + 1.5, pos.Z + 0.5, 0.0, 0.0, 0.0, s_none);
    }

    internal static void Flame(Level level, BlockPos pos, int ticks)
    {
        double x = pos.X + 0.5;
        double y = pos.Y + 2.0;
        double z = pos.Z + 0.5;
        if (ticks % FlameRate == 0)
        {
            level.AddParticle(ParticleType.ParticleLargeSmoke, x, y, z, 0.0, 0.0, 0.0, s_none);
            level.AddParticle(LargeFlame, x, y, z, 0.0, FlameRise, 0.0, s_none);
            foreach (Direction side in Direction.Values)
            {
                if (side.Axis != DirectionAxis.Y)
                    level.AddParticle(LargeFlame, x + side.StepX, y, z + side.StepZ, side.StepX * -FlameInward,
                        FlameRise, side.StepZ * -FlameInward, s_none);
            }
        }

        if (ticks % RoarRate == 0)
            Roar(level, x, y - 0.5, z, TwilightSounds.JetActive);
        else if (ticks == 1)
            Roar(level, x, y - 0.5, z, TwilightSounds.JetStart);
    }

    private static void Roar(Level level, double x, double y, double z, SoundEvent sound)
    {
        Random random = level.Random;
        level.PlayLocalSound(x, y, z, sound, SoundSource.Blocks, 1.0f + random.NextFloat(),
            random.NextFloat() * 0.7f + 0.3f, false, TwilightSounds.Range);
    }
}

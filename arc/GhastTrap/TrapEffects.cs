using System;
using ArcTwilightForest.Jets;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.GhastTrap;

internal static class TrapEffects
{
    private const int WatchRate = 20;
    private const int HumRate = 10;
    private const int AlarmRate = 5;
    private const int BeamCount = 5;
    private const int SpinTicks = 100;
    private const int WarmTicks = 30;
    private const int OnTicks = 80;
    private const int SmokeRate = 4;
    private const double SpinTurn = 10.0;
    private const double SpinWidth = 2.5;
    private const double SpinHeight = 20.0;
    private const double SmokeHeight = 1.05;
    private const float SpinPitch = 4.0f;

    internal static void Draw(Level level, BlockPos pos, LivingEntity ghast)
    {
        for (int i = 0; i < BeamCount; ++i)
            Show(level, pos, ghast.X - pos.X - 0.5, ghast.Y + ghast.GetEyeHeight() - pos.Y - 1.0,
                ghast.Z - pos.Z - 0.5);
    }

    internal static void Hum(Level level, BlockPos pos, int ticks, int charge, LivingEntity watched)
    {
        if (ticks % WatchRate == 0 && watched != null)
            Draw(level, pos, watched);
        if (charge >= 1 && ticks % HumRate == 0)
        {
            GhastTrapBlock.Sparkle(level, pos);
            Play(level, pos, TwilightSounds.GhastTrapAmbient, 1.0f, 1.0f);
        }

        if (charge >= 2)
        {
            Smoke(level, pos, ParticleType.ParticleSmoke, 0.0);
            if (ticks % HumRate == 0)
                Play(level, pos, TwilightSounds.GhastTrapAmbient, 1.2f, 0.8f);
        }

        if (charge < 3)
            return;
        Smoke(level, pos, ParticleType.ParticleLargeSmoke, 0.05);
        GhastTrapBlock.Sparkle(level, pos);
        if (ticks % AlarmRate == 0)
            Play(level, pos, TwilightSounds.GhastTrapAmbient, 1.5f, 2.0f);
    }

    internal static void Spin(Level level, BlockPos pos, int ticks)
    {
        if (ticks < SpinTicks)
        {
            double x = Math.Cos(ticks / SpinTurn) * SpinWidth;
            double z = Math.Sin(ticks / SpinTurn) * SpinWidth;
            Show(level, pos, x, SpinHeight, z);
            Show(level, pos, -x, SpinHeight, -z);
            Show(level, pos, -x, SpinHeight / 2.0, z);
            Show(level, pos, x, SpinHeight / 2.0, -z);
            Show(level, pos, x / 2.0, SpinHeight / 4.0, z / 2.0);
            Show(level, pos, -x / 2.0, SpinHeight / 4.0, -z / 2.0);
        }
        else if (ticks > SpinTicks && ticks % SmokeRate == 0)
            JetSparks.Smoke(level, pos, ticks);

        SoundEvent sound = ticks < WarmTicks ? TwilightSounds.GhastTrapWarmup :
            ticks < OnTicks ? TwilightSounds.GhastTrapOn : TwilightSounds.GhastTrapSpindown;
        Play(level, pos, sound, 1.0f, SpinPitch);
    }

    private static void Show(Level level, BlockPos pos, double x, double y, double z) =>
        level.AddParticle(TwilightTraps.Beam, pos.X + 0.5, pos.Y + 1.0, pos.Z + 0.5, x, y, z, Array.Empty<int>());

    private static void Smoke(Level level, BlockPos pos, ParticleType smoke, double lift)
    {
        Random random = level.Random;
        level.AddParticle(smoke, pos.X + 0.1 + random.NextFloat() * 0.8, pos.Y + SmokeHeight,
            pos.Z + 0.1 + random.NextFloat() * 0.8, Drift(random), lift, Drift(random), Array.Empty<int>());
    }

    private static double Drift(Random random) => (random.NextFloat() - random.NextFloat()) * 0.05;

    private static void Play(Level level, BlockPos pos, SoundEvent sound, float volume, float pitch) =>
        level.PlayLocalSound(pos.X + 0.5, pos.Y + 1.5, pos.Z + 0.5, sound, SoundSource.Blocks, volume, pitch, false,
            TwilightSounds.Range);
}

using System;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal static class LichDeath
{
    internal const int CrownFall = BurstTicks * 5;
    internal const int CrownLanded = CrownFall + 16;
    internal const int Ticks = CrownRests + SpiralTicks;
    private const int BurstTicks = 23;
    private const int CrownRests = CrownLanded + 32;
    private const int SpiralTicks = 132;
    private const double Width = 0.7;
    private const float SmokeOdds = 0.33f;
    private const double SpiralStep = 0.2;
    private const double SpiralReach = 1.75;

    private static readonly int[] s_none = Array.Empty<int>();
    private static readonly int[] s_bone = { Item.GetId(GameItems.Bone) };

    internal static void Draw(Lich lich)
    {
        int time = lich.DeathTime;
        if (time <= CrownFall)
            Crumble(lich, time);
        else if (time == CrownLanded)
            Scatter(lich, ParticleType.ParticleExplode, 3, 0.0);
        else if (time > CrownRests)
            Spiral(lich, (double)(time - CrownRests) / SpiralTicks);
        if (time > CrownLanded && lich.GetRandom().NextFloat() <= SmokeOdds)
            Scatter(lich, ParticleType.ParticleSmoke, 1, 0.1);
    }

    private static void Crumble(Lich lich, int time)
    {
        bool isLast = time == CrownFall;
        bool isBurst = time % BurstTicks == 0;
        if (isBurst)
            lich.Level.PlayLocalSound(lich.X, lich.Y, lich.Z,
                isLast ? lich.Boss.Mob.Voice.Death : lich.Boss.Mob.Voice.Hurt, SoundSource.Hostile,
                lich.GetSoundVolume(), lich.GetVoicePitch(), false, TwilightSounds.Range);
        ShedBones(lich, isBurst ? 12 : 3, isBurst ? null : ParticleType.ParticleSmoke);
        if (isBurst)
        {
            ShedBones(lich, 7, ParticleType.ParticleExplode);
            Scatter(lich, ParticleType.ParticleSmoke, isLast ? 18 : 6, 1.0);
        }

        if (isLast)
            ShedBones(lich, 32, ParticleType.ParticleExplode);
    }

    private static void ShedBones(Lich lich, int count, ParticleType between)
    {
        for (int i = 0; i < count; ++i)
            if (between == null || lich.GetRandom().NextBoolean())
                Shed(lich, ParticleType.ParticleIconCrack, 1.0, s_bone);
            else
                Shed(lich, between, 1.0, s_none);
    }

    private static void Scatter(Lich lich, ParticleType particle, int count, double height)
    {
        for (int i = 0; i < count; ++i)
            Shed(lich, particle, height, s_none);
    }

    private static void Shed(Lich lich, ParticleType particle, double height, int[] data)
    {
        Random random = lich.GetRandom();
        lich.Level.AddParticle(particle, lich.X + (random.NextDouble() - 0.5) * Width,
            lich.Y + random.NextDouble() * lich.BbHeight * height, lich.Z + (random.NextDouble() - 0.5) * Width, 0.0,
            0.0, 0.0, data);
    }

    private static void Spiral(Lich lich, double progress)
    {
        BlockPos chest = lich.ChestSpot;
        var start = new Vector3d(lich.X, lich.Y + 0.45, lich.Z);
        var end = new Vector3d(chest.X + 0.5, chest.Y + 0.5, chest.Z + 0.5);
        Vector3d middle = start + (end - start) * Math.Min(progress * 2.0, 1.0);
        double turn = progress * progress * 2.0;
        double reach = (Math.Cos((progress + 0.5) * Math.PI * 2.0) + 1.0) * 0.5 * SpiralReach;
        for (double i = 0.0; i < 1.0; i += SpiralStep)
        {
            double angle = (turn + i) * Math.PI * 2.0;
            lich.Level.AddParticle(CandleFlames.Ominous, middle.X + Math.Sin(angle) * reach, middle.Y - 0.25,
                middle.Z + Math.Cos(angle) * reach, 0.0, 0.0, 0.0, s_none);
        }
    }
}

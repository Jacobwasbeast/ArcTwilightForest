using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

internal sealed class KnightFading
{
    internal const int FloatTicks = 18;
    internal const int TrailTicks = 70;
    private const int Crumbs = 10;
    private const int CloudChance = 4;
    private const int ShardChance = 5;
    private const int Clouds = 20;
    private const double Drift = 0.02;
    private const int Wisps = 3;
    private const double WispSpread = 0.15;
    private const double SwirlSize = 0.25;
    private const int SwirlOffset = 8;

    private readonly KnightPhantom _knight;

    internal KnightFading(KnightPhantom knight) => _knight = knight;

    internal bool IsShown { get; private set; } = true;

    internal void Show()
    {
        bool isAnyAlive = false;
        bool areAllFaded = true;
        foreach (KnightPhantom knight in _knight.FindKnights())
        {
            isAnyAlive |= knight.IsAlive();
            areAllFaded &= knight.DeathTime >= FloatTicks;
        }

        bool isEnding = isAnyAlive || _knight.IsOver;
        IsShown = _knight.DeathTime <= FloatTicks && isEnding;
        if (areAllFaded)
            Swirl(Math.Min((_knight.DeathTime - FloatTicks + 1.0) / TrailTicks, 1.0));
        else if (isEnding && _knight.DeathTime == FloatTicks)
            Burst();
        else if (isEnding && _knight.DeathTime < FloatTicks)
            Crumble();
        else if (isEnding)
            Swirl(0.0);
    }

    private void Swirl(double progress)
    {
        BlockPos chest = _knight.ChestSpot;
        var start = new Vector3d(_knight.X, _knight.Y + 1.0, _knight.Z);
        var end = new Vector3d(chest.X + 0.5, chest.Y + 0.5, chest.Z + 0.5);
        double time = _knight.TickCount + _knight.Id * SwirlOffset;
        Vector3d spot = start + (end - start) * progress + new Vector3d(Math.Sin(time * 0.3), Math.Sin(time * 0.15),
            Math.Cos(time * 0.35)) * SwirlSize;
        Random random = _knight.GetRandom();
        for (int i = 0; i < Wisps; ++i)
            Add(ParticleType.ParticleSmoke,
                spot + new Vector3d(random.NextDouble() - 0.5, random.NextDouble() - 0.5, random.NextDouble() - 0.5) *
                (WispSpread * i), default, Array.Empty<int>());
    }

    private void Burst()
    {
        for (int i = 0; i < Clouds; ++i)
            Cloud(3.0);
    }

    private void Crumble()
    {
        Random random = _knight.GetRandom();
        for (int i = 0; i < Crumbs; ++i)
        {
            if (random.NextInt(CloudChance) == 0)
                Cloud(1.5);
            if (random.NextInt(ShardChance) == 0)
                _knight.ShedShard();
        }
    }

    private void Cloud(double spread)
    {
        Random random = _knight.GetRandom();
        var spot = new Vector3d(_knight.X + (random.NextDouble() - 0.5) * spread * _knight.BbWidth,
            _knight.Y + random.NextDouble() * _knight.BbHeight,
            _knight.Z + (random.NextDouble() - 0.5) * spread * _knight.BbWidth);
        Add(random.NextBoolean() ? ParticleType.ParticleSmoke : ParticleType.ParticleExplode, spot,
            new Vector3d(random.NextGaussian(), random.NextGaussian(), random.NextGaussian()) * Drift,
            Array.Empty<int>());
    }

    private void Add(ParticleType particle, Vector3d spot, Vector3d speed, int[] data) =>
        _knight.Level.AddParticle(particle, spot.X, spot.Y, spot.Z, speed.X, speed.Y, speed.Z, data);
}

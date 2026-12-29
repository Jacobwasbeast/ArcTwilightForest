using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses;

internal class BossSummons
{
    private const int ShortRange = 9;
    private const int LongRange = 50;

    private readonly Func<Level, ForestBoss> _create;

    internal BossSummons(Func<Level, ForestBoss> create, ParticleType particle)
    {
        _create = create;
        Particle = particle;
    }

    internal ParticleType Particle { get; }
    internal int Range { get; private init; } = ShortRange;
    internal bool IsFarSighted
    {
        init => Range = value ? LongRange : ShortRange;
    }

    internal int Lowest { get; init; } = int.MinValue;
    internal int Highest { get; init; } = int.MaxValue;

    internal bool IsWatched(Level level, BlockPos pos) =>
        level.GetNearestPlayer(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, Range, false, double.MaxValue) is { } player &&
        player.Y > (double)pos.Y + Lowest && player.Y < (double)pos.Y + Highest;

    internal virtual bool Summon(Level level, BlockPos pos)
    {
        BlockPos below = pos.Below();
        bool hasFloor = level.GetBlockState(below).GetMaterial().BlocksMotion();
        ForestBoss boss = Place(level, hasFloor ? pos : below, pos);
        return level.AddEntity(boss);
    }

    protected ForestBoss Place(Level level, BlockPos feet, BlockPos home)
    {
        ForestBoss boss = _create(level);
        boss.MoveTo(feet.X + 0.5, feet.Y, feet.Z + 0.5, level.Random.NextFloat() * 360.0f, 0.0f);
        boss.FinalizeMobSpawn(level.GetCurrentDifficultyAt(feet), null, "");
        boss.Settle(home);
        return boss;
    }
}

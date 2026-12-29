using System;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses;

public sealed class BossSpawnerEntity : BlockEntity, ITickable
{
    public override ulong GetType() => TwilightBosses.SpawnerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BossSpawnerEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.GetBlockState(Pos).GetBlock() is not BossSpawnerBlock { Summons: var summons } ||
            !summons.IsWatched(Level, Pos))
            return;
        if (Level.IsClientSide)
            Level.AddParticle(summons.Particle, Pos.X + Level.Random.NextFloat(), Pos.Y + Level.Random.NextFloat(),
                Pos.Z + Level.Random.NextFloat(), 0.0, 0.0, 0.0, Array.Empty<int>());
        else if (Level.GetDifficulty() != Difficulty.Peaceful && summons.Summon(Level, Pos))
            Level.DestroyBlock(Pos, false);
    }
}

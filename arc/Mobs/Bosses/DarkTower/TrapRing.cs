using System.Collections.Generic;
using ArcTwilightForest.GhastTrap;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

internal sealed class TrapRing
{
    private const int Reach = 64;
    private const int GuardCount = 4;
    private const double GuardWidth = 8.0;
    private const double GuardHeight = 16.0;
    private const int NestsPerCall = 2;
    private const int LitterSize = 6;
    private const int LitterWidth = 4;
    private const int LitterHeight = 8;
    private const int BoltLift = 4;

    private readonly UrGhast _ghast;

    internal TrapRing(UrGhast ghast) => _ghast = ghast;

    internal List<BlockPos> Traps { get; } = new();

    private Level Level => _ghast.Level;

    internal void Forget() => Traps.RemoveAll(pos => !IsUsable(pos));

    internal void Search()
    {
        BlockPos center = _ghast.Lookout;
        for (int x = center.X - Reach >> 4; x <= center.X + Reach >> 4; ++x)
            for (int z = center.Z - Reach >> 4; z <= center.Z + Reach >> 4; ++z)
                if (Level.HasChunkAt(new BlockPos(x << 4, center.Y, z << 4)))
                    Search(center, x, z);
    }

    internal bool IsGuarded()
    {
        foreach (BlockPos trap in Traps)
        {
            AABB box = AABB.NewTemp(trap.X + 0.5, trap.Y + 0.5, trap.Z + 0.5, trap.X + 1.5, trap.Y + 1.5, trap.Z + 1.5)
                .Grow(GuardWidth, GuardHeight, GuardWidth);
            if (Level.GetEntitiesOfClass(typeof(CarminiteGhastling), box).Count >= GuardCount)
                return true;
        }

        return false;
    }

    internal void CallGhastlings()
    {
        var nests = new List<BlockPos>(Traps);
        Random random = _ghast.GetRandom();
        for (int i = 0; i < NestsPerCall && nests.Count > 0; ++i)
        {
            int chosen = random.NextInt(nests.Count);
            Hatch(nests[chosen], random);
            nests.RemoveAt(chosen);
        }
    }

    private void Search(BlockPos center, int chunkX, int chunkZ)
    {
        foreach ((BlockPos pos, BlockEntity entity) in Level.GetChunk(chunkX, chunkZ).BlockEntityMap)
            if (entity is GhastTrapBlockEntity && center.DistSqr(pos.X, pos.Y, pos.Z) <= Reach * Reach &&
                !Traps.Contains(pos) && IsUsable(pos))
                Traps.Add(pos);
    }

    private bool IsUsable(BlockPos pos) =>
        Level.GetBlockState(pos).GetBlock() is GhastTrapBlock && Level.CanSeeSky(pos.Above());

    private void Hatch(BlockPos nest, Random random)
    {
        Level.AddGlobalEntity(new LightningBolt(Level, nest.X, nest.Y + BoltLift, nest.Z, true));
        for (int i = 0; i < LitterSize; ++i)
        {
            var ghastling = new CarminiteGhastling(Level);
            ghastling.MoveTo(nest.X + (random.NextDouble() - random.NextDouble()) * LitterWidth,
                nest.Y + random.NextDouble() * LitterHeight,
                nest.Z + (random.NextDouble() - random.NextDouble()) * LitterWidth, random.NextFloat() * 360.0f, 0.0f);
            ghastling.BecomeMinion();
            ghastling.FinalizeMobSpawn(Level.GetCurrentDifficultyAt(new BlockPos(ghastling)), null, "");
            Level.AddEntity(ghastling);
            ghastling.SpawnAnim();
        }
    }
}

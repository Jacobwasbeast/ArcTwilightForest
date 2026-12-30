using System;
using System.Collections.Generic;
using Arc.Api.Dimension;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Portals;

internal static class PortalTrip
{
    private const double ForestBlocksPerBlock = 8.0;
    private const int ForestSearch = 200;
    private const int OverworldSearch = (int)(ForestSearch / ForestBlocksPerBlock);
    private const double BorderMargin = 32.0;
    private const int ChunksAround = 2;

    internal static void Send(ServerLevel origin, Entity entity)
    {
        bool entering = origin.Dimension.GetDimensionType() != TwilightWorld.Forest;
        ServerLevel level = ArcDimensions.GetWorld(entering ? TwilightWorld.Forest : DimensionType.Overworld);
        if (level == null)
            return;
        double scale = entering ? ForestBlocksPerBlock : 1.0 / ForestBlocksPerBlock;
        double x = entity.X * scale;
        double z = entity.Z * scale;
        level.ClampWithinLevelBounds(ref x, ref z, BorderMargin);
        BlockPos portal = FindOrBuild(level, (int)Math.Floor(x), (int)Math.Floor(z),
            entering ? ForestSearch : OverworldSearch, entity as Player);
        BlockPos stand = FindStand(level, portal);
        Entity arrived = ArcDimensions.Teleport(entity, level,
            new TeleportTarget(stand.X + 0.5, stand.Y + 1.0, stand.Z + 0.5, entity.YRot, entity.XRot));
        if (arrived != null)
            arrived.PortalCooldown = arrived.GetDimensionChangingDelay();
    }

    private static BlockPos FindOrBuild(ServerLevel level, int x, int z, int radius, Player traveller)
    {
        PortalSites sites = PortalSites.Get(level);
        BlockPos? known = sites.FindNearest(level, x, z, radius);
        BlockPos portal = known ?? FindGround(level, new BlockPos(x, 0, z), traveller);
        for (int dx = -ChunksAround; dx <= ChunksAround; ++dx)
        {
            for (int dz = -ChunksAround; dz <= ChunksAround; ++dz)
                level.GetChunkSource().Create((portal.X >> 4) + dx, (portal.Z >> 4) + dz);
        }

        if (known != null)
            return portal;
        PortalFrame.Build(level, portal);
        sites.Add(portal);
        return portal;
    }

    private static BlockPos FindGround(ServerLevel level, BlockPos wanted, Player traveller)
    {
        BlockPos safe = PortalSafety.FindSafe(level, wanted, traveller);
        return PortalGround.Find(level, safe.X, safe.Z);
    }

    private static BlockPos FindStand(ServerLevel level, BlockPos portal)
    {
        var pool = new List<BlockPos> { portal };
        var seen = new HashSet<BlockPos> { portal };
        var stands = new List<BlockPos>();
        for (int i = 0; i < pool.Count; ++i)
        {
            foreach (Direction side in PortalPool.Sides)
            {
                BlockPos pos = pool[i].Relative(side);
                if (!seen.Add(pos))
                    continue;
                if (level.GetBlockState(pos).GetBlock() == TwilightPortals.Portal)
                    pool.Add(pos);
                else if (ForestPlantBlock.HasSolidTop(level, pos) && HasRoom(level, pos))
                    stands.Add(pos);
            }
        }

        return stands.Count == 0 ? portal : stands[level.Random.NextInt(stands.Count)];
    }

    private static bool HasRoom(Level level, BlockPos pos)
    {
        return !level.HasBlockCubes(AABB.NewTemp(pos.X, pos.Y + 1.0, pos.Z, pos.X + 1.0, pos.Y + 3.0, pos.Z + 1.0));
    }
}

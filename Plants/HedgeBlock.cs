using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Plants;

public sealed class HedgeBlock : Block
{
    private const float Prick = 3.0f;
    private const int PrickDelay = 10;
    private const double WatchRange = 8.0;
    private const double Reach = 6.0;
    private static readonly AABB s_collision = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.9375, 1.0);

    internal HedgeBlock() : base(Material.Cactus)
    {
    }

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => s_collision;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type)
    {
        return false;
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity) => Hurt(entity);

    public override void StepOn(Level level, BlockPos pos, Entity entity) => Hurt(entity);

    public override void Attack(Level level, BlockPos pos, Player player)
    {
        if (level.IsClientSide)
            return;
        player.Hurt(DamageSource.Cactus, Prick);
        level.AddToTickNextTick(pos, this, PrickDelay);
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        player.Hurt(DamageSource.Cactus, Prick);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        List<Player> players = level.Players;
        foreach (Player player in players)
        {
            if (!player.Swinging || player.DistanceToSqr(pos) > WatchRange * WatchRange)
                continue;
            HitResult hit = player.Pick(Reach, 1.0f);
            if (hit == null || hit.Type != HitResultType.Block || !hit.AsBlockPos.Equals(pos))
                continue;
            player.Hurt(DamageSource.Cactus, Prick);
            level.AddToTickNextTick(pos, this, PrickDelay);
        }
    }

    private static void Hurt(Entity entity)
    {
        if (Pricks(entity))
            entity.Hurt(DamageSource.Cactus, Prick);
    }

    private static bool Pricks(Entity entity)
    {
        for (; entity != null; entity = entity.GetVehicle())
        {
            if (entity is Spider or ItemEntity)
                return false;
        }

        return true;
    }
}

using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Combat;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Thorns;

public class ThornsBlock : RotatedPillarBlockImpl
{
    private const float Prick = 4.0f;
    private const int RandomShoots = 3;
    private const int LongestShoot = 3;
    private const double Low = 0.1875;
    private const double High = 0.8125;
    private static readonly Tag<Item> s_unharmed =
        TagRegistry.Item(new Identifier(TwilightForestMod.Id + ":immune_to_thorns"));
    private static readonly AABB s_core = AABB.NewPermanent(Low, Low, Low, High, High, High);

    internal ThornsBlock(MaterialColor color) : base(Material.Wood, color)
    {
    }

    public override void DerivedInit()
    {
        base.DerivedInit();
        BlockState state = DefaultBlockState;
        foreach (Direction direction in Direction.Values)
            state = state.SetValue(ThornSides.Of(direction), false);
        RegisterDefaultState(state);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type)
    {
        return false;
    }

    public override BlockState FillVirtualBlockStateProperties(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        foreach (Direction direction in Direction.Values)
        {
            Block neighbor = levelSource.GetBlock(pos.Relative(direction));
            state = state.SetValue(ThornSides.Of(direction), TwilightThorns.JoinsThorns(neighbor));
        }

        return state;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        if (levelSource == null)
            return s_core;
        state = FillVirtualBlockStateProperties(state, levelSource, pos);
        return AABB.NewTemp(Joins(state, Direction.West) ? 0.0 : Low, Joins(state, Direction.Down) ? 0.0 : Low,
            Joins(state, Direction.North) ? 0.0 : Low, Joins(state, Direction.East) ? 1.0 : High,
            Joins(state, Direction.UP) ? 1.0 : High, Joins(state, Direction.South) ? 1.0 : High);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (!isActualState)
            state = FillVirtualBlockStateProperties(state, level, pos);
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_core);
        foreach (Direction direction in Direction.Values)
        {
            if (Joins(state, direction))
                AddCollisionAABB(pos, entityBox, collidingBoxes, ThornSides.ArmOf(direction));
        }
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (entity is not ItemEntity item || !s_unharmed.Contains(item.GetItem().GetItem()))
            entity.Hurt(TwilightDamage.ThornBush, Prick);
    }

    public override void StepOn(Level level, BlockPos pos, Entity entity)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() == this && GetAxis(state) == DirectionAxis.Y)
            EntityInside(level, pos, state, entity);
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (player.Abilities.Instabuild)
            return false;
        if (!level.IsClientSide)
            Burst(level, pos, GetAxis(state));
        return true;
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
    }

    public override Item GetResource(BlockState state, ConsolesForever.Util.Math.Random random, int lootBonus)
    {
        return ConsolesForever.Items.Items.Air;
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        var properties = new Property[Direction.Values.Count + 1];
        properties[0] = RotatedPillarBlockAxisProperty;
        for (int i = 0; i < Direction.Values.Count; ++i)
            properties[i + 1] = ThornSides.Of(Direction.Values[i]);
        return new BlockStateDefinition(this, properties, (uint)properties.Length);
    }

    private static bool Joins(BlockState state, Direction direction) => state.GetValue(ThornSides.Of(direction));

    private static void Burst(Level level, BlockPos pos, DirectionAxis axis)
    {
        foreach (Direction direction in Direction.Values)
        {
            if (direction.Axis == axis)
                Shoot(level, pos, direction);
        }

        for (int i = 0; i < RandomShoots; ++i)
            Shoot(level, pos, Direction.Values[level.Random.NextInt(Direction.Values.Count)]);
    }

    private static void Shoot(Level level, BlockPos pos, Direction direction)
    {
        int length = level.Random.NextInt(LongestShoot);
        BlockState shoot =
            TwilightThorns.GreenThorns.DefaultBlockState.SetValue(RotatedPillarBlockAxisProperty, direction.Axis);
        for (int i = 1; i <= length; ++i)
        {
            BlockPos next = pos.Relative(direction, i);
            if (!level.IsEmptyBlock(next))
                return;
            level.SetBlock(next, shoot, UpdateClients, false);
        }
    }
}

using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Combat;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Bushes;

public sealed class OreberryBushBlock : BushBlock
{
    private const float Scratch = 1.0f;
    private const int BrightestHome = 12;
    private const int BrightestGrowth = 9;
    private const double Inset = 0.01;
    private static readonly AABB s_prickly =
        AABB.NewPermanent(Inset, 0.0, Inset, 1.0 - Inset, 1.0 - Inset, 1.0 - Inset);
    private static readonly Tag<Block> s_soils =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":oreberry_bushes_survive"));

    private readonly bool _likesLight;

    internal OreberryBushBlock(string berries, bool likesLight) : base(berries) => _likesLight = likesLight;

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (entity is not ItemEntity)
            entity.Hurt(TwilightDamage.Oreberry, Scratch);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (BushShape.IsFull(state.GetValue(Age)) && entity != null)
            AddCollisionAABB(pos, entityBox, collidingBoxes, s_prickly);
        else
            base.AddCollisionAABBs(state, level, pos, entityBox, collidingBoxes, entity, isActualState);
    }

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type)
    {
        return false;
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return base.CanSurvive(level, pos, state) && IsDim(level, pos, BrightestHome);
    }

    protected override bool CanStandOn(Block soil) => s_soils.Contains(soil);

    protected override bool CanGrowAt(Level level, BlockPos pos, BlockState state)
    {
        return base.CanGrowAt(level, pos, state) && IsDim(level, pos, BrightestGrowth);
    }

    private bool IsDim(Level level, BlockPos pos, int brightest)
    {
        return _likesLight || level.GetDaytimeRawBrightness(pos) <= brightest;
    }
}

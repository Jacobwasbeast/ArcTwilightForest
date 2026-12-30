using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Water;

public sealed class HugeWaterLilyBlock : WaterlilyBlock
{
    private static readonly AABB s_shape = AABB.NewPermanent(0.1, 0.1, 0.1, 0.9, 0.9, 0.9);

    internal HugeWaterLilyBlock()
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => NullAABB;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
    }
}

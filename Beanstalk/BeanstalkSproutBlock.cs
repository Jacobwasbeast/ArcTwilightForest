using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Beanstalk;

public sealed class BeanstalkSproutBlock : Block, IEntityBlock
{
    internal BeanstalkSproutBlock() : base(Material.Plant)
    {
        BlockEntity = true;
        DerivedInit();
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightBeanstalk.SproutType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => null;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }
}

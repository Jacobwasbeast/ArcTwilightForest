using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Reactor;

public sealed class DebrisBlock : Block, IEntityBlock
{
    internal DebrisBlock() : base(Material.Stone)
    {
        BlockEntity = true;
        DerivedInit();
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightReactor.DebrisType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return levelSource?.GetBlockEntity(pos) is DebrisBlockEntity debris
            ? debris.Shape.Box
            : FullBlockShape;
    }

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => FullBlockShape;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, FullBlockShape);
    }
}

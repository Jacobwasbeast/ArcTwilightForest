using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public sealed class RoyalCarpetBlock : Block
{
    private static readonly AABB s_shape = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.0625, 1.0);
    private static readonly AABB s_solid = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.0, 1.0);

    internal RoyalCarpetBlock() : base(Material.ClothDecoration) => DerivedInit();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override void AddCollisionAABB(BlockPos pos, AABB entityBox, List<AABB> collidingBoxes, AABB blockBox)
    {
        AABB box = s_solid.Move(pos);
        if (entityBox.Intersects(box))
            collidingBoxes.Add(box);
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) =>
        direction == Direction.Down ? BlockFaceShape.Solid : BlockFaceShape.Undefined;

    public override bool MayPlace(Level level, BlockPos pos) =>
        base.MayPlace(level, pos) && CanSurvive(level, pos, null);

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state) => !level.IsEmptyBlock(pos.Below());

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (CanSurvive(level, pos, state))
            return;
        SpawnResources(level, pos, state, 0);
        level.RemoveBlock(pos);
    }
}

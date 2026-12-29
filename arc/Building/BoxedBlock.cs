using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Building;

public abstract class BoxedBlock : Block
{
    protected BoxedBlock(Material material, MaterialColor color) : base(material, color)
    {
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type)
    {
        return false;
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        AABB[] boxes = GetBoxesAt(state, levelSource, pos);
        AABB whole = boxes[0];
        for (int i = 1; i < boxes.Length; ++i)
            whole = whole.Minmax(boxes[i]);
        return whole;
    }

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        foreach (AABB box in GetBoxesAt(state, level, pos))
            boxes.Add(box.Move(pos));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        foreach (AABB box in GetSolidBoxesAt(state, level, pos))
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        HitResult nearest = null;
        double farthest = 0.0;
        foreach (AABB box in GetBoxesAt(state, level, pos))
        {
            HitResult hit = Clip(pos, from, to, box);
            double distance = hit == null ? 0.0 : hit.Location.DistanceToSqr(to);
            if (hit == null || nearest != null && distance <= farthest)
                continue;
            nearest = hit;
            farthest = distance;
        }

        return nearest;
    }

    protected abstract AABB[] GetBoxes(BlockState state);

    protected virtual AABB[] GetSolidBoxes(BlockState state) => GetBoxes(state);

    protected virtual AABB[] GetBoxesAt(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return GetBoxes(Resolve(state, levelSource, pos));
    }

    protected virtual AABB[] GetSolidBoxesAt(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return GetSolidBoxes(Resolve(state, levelSource, pos));
    }

    private BlockState Resolve(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return levelSource == null ? state : FillVirtualBlockStateProperties(state, levelSource, pos);
    }
}

using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class FencePlanner
{
    private const string Template = "lich_tower/outer_fence_";
    private const int FullLength = 7;
    private const int Sink = 2;
    private const int SideReach = 64;
    private const int ClearingReach = 3;

    private readonly LandmarkLayout _layout;
    private readonly TowerBase _tower;
    private readonly IReadOnlyList<BoundingBox> _footings;
    private readonly List<BlockPos> _posts = new();

    internal FencePlanner(LandmarkLayout layout, TowerBase tower, IReadOnlyList<BoundingBox> footings)
    {
        _layout = layout;
        _tower = tower;
        _footings = footings;
    }

    internal IReadOnlyList<BlockPos> Posts => _posts;

    internal void Lay(BlockPos gate, Direction outward)
    {
        if (Add(FullLength, gate.Below(Sink), Direction.UP, outward, TowerJoints.FenceSource) is not { } front ||
            _footings.Count == 0)
            return;
        Direction side = _tower.Join.Source.Front;
        new FenceWalker(this, _layout.Random, TowerJoints.LeftFence, Rotation.Clockwise90,
            FindFooting(side.GetClockWise())).Walk(front);
        new FenceWalker(this, _layout.Random, TowerJoints.RightFence, Rotation.Counterclockwise90,
            FindFooting(side.GetCounterClockWise())).Walk(front);
    }

    internal PerimeterFence Add(int length, BlockPos pos, Direction front, Direction top, string joint)
    {
        if (JoinedTemplate.Find(Template + (char)('0' + length), pos, front, top, joint, _layout.Random) is
            not { } join)
            return null;
        var fence = new PerimeterFence(join, _layout.Random);
        _layout.Add(fence);
        foreach (TemplateJoint spare in join.Spare)
        {
            if (spare.Name is TowerJoints.LeftFence or TowerJoints.RightFence)
                _posts.Add(spare.Pos);
        }

        if (fence.IsEnd)
            AddClearing(join.Source);
        return fence;
    }

    private void AddClearing(TemplateJoint source)
    {
        Direction outside = source.Top.GetOpposite();
        BlockPos center = source.Pos.Relative(outside, Sink).Above(Sink);
        _layout.Add(new FenceClearing(new BoundingBox(center.X - ClearingReach, center.Y - ClearingReach,
            center.Z - ClearingReach, center.X + ClearingReach, center.Y + ClearingReach, center.Z + ClearingReach),
            outside));
    }

    private BoundingBox FindFooting(Direction side)
    {
        BlockPos goal = _tower.Box.GetCenter().Relative(side, SideReach);
        BoundingBox closest = null;
        long least = long.MaxValue;
        foreach (BoundingBox footing in _footings)
        {
            BlockPos center = footing.GetCenter();
            long alongX = center.X - goal.X;
            long alongZ = center.Z - goal.Z;
            long distance = alongX * alongX + alongZ * alongZ;
            if (distance >= least)
                continue;
            least = distance;
            closest = footing;
        }

        return new BoundingBox(closest!.X0 + 1, closest.Y0 + 1, closest.Z0 + 1, closest.X1 - 1, closest.Y1 - 1,
            closest.Z1 - 1);
    }
}

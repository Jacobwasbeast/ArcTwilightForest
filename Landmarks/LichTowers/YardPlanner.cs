using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class YardPlanner
{
    private const int ShortestPath = 24;
    private const int PathSpread = 8;
    private const int Height = 10;
    private const int DoorLift = 4;
    private const int GateGap = 6;
    private const int SideSpan = 24;
    private const int PathPadding = 4;
    private const int LightMargin = 3;
    private const int YardMargin = 3;
    private const int WallGap = 5;
    private const int GraveTries = 5;
    private const int NearestGrave = 2;
    private const int GraveSpread = 3;
    private const float FirstCrossing = 0.2f;
    private const float LastCrossing = 0.8f;
    private const float FirstGrave = 0.05f;
    private const float LastGrave = 0.95f;

    private readonly LandmarkLayout _layout;
    private readonly Random _random;
    private readonly TowerFoyer _foyer;
    private readonly int _ground;

    internal YardPlanner(LandmarkLayout layout, TowerFoyer foyer)
    {
        _layout = layout;
        _random = layout.Random;
        _foyer = foyer;
        _ground = foyer.Ground;
    }

    internal void Lay(FencePlanner fence)
    {
        foreach (TemplateJoint joint in _foyer.Join.Spare)
        {
            if (joint.Target != TowerJoints.Path)
                continue;
            Lay(fence, joint.Pos);
            return;
        }
    }

    private void Lay(FencePlanner fence, BlockPos door)
    {
        Direction outward = _foyer.Outward;
        BlockPos gate = door.Relative(outward, ShortestPath + _random.NextInt(PathSpread));
        fence.Lay(new BlockPos(gate.X, _ground, gate.Z), outward);
        LayPaths(door.Relative(outward), gate.Relative(outward.GetOpposite(), GateGap), outward);
        LaySoil(fence.Posts);
    }

    private void LayPaths(BlockPos door, BlockPos gate, Direction outward)
    {
        BoundingBox main = MakeBox(door, gate, PathPadding);
        _layout.Add(new YardPath(main, outward));
        BlockPos crossing = Between(door, gate, RollBetween(FirstCrossing, LastCrossing));
        Direction left = outward.GetClockWise();
        Direction right = outward.GetCounterClockWise();
        BlockPos leftEnd = crossing.Relative(left, SideSpan);
        BlockPos rightEnd = crossing.Relative(right, SideSpan);
        BlockPos back = door.Relative(outward.GetOpposite(), SideSpan);
        var plots = new[]
        {
            new YardPlot(MakeBox(leftEnd, rightEnd, 1), left),
            new YardPlot(MakeBox(leftEnd, back.Relative(left, SideSpan), 1), outward),
            new YardPlot(MakeBox(rightEnd, back.Relative(right, SideSpan), 1), outward)
        };
        foreach (YardPlot plot in plots)
            _layout.Add(plot);
        bool isAlongZ = outward.Axis == DirectionAxis.Z;
        int aside = isAlongZ ? LightMargin : 0;
        int along = isAlongZ ? 0 : LightMargin;
        _layout.Add(new YardLights(new BoundingBox(main.X0 - aside, main.Y0, main.Z0 - along, main.X1 + aside,
            main.Y1, main.Z1 + along), outward));
        foreach (YardPlot plot in plots)
            LayGraves(plot);
    }

    private void LayGraves(YardPlot plot)
    {
        BoundingBox box = plot.Box;
        bool isAlongZ = plot.Facing.Axis == DirectionAxis.Z;
        for (int i = 0; i < GraveTries; ++i)
        {
            Direction side = _random.NextBoolean() ? plot.Facing.GetClockWise() : plot.Facing.GetCounterClockWise();
            float share = RollBetween(FirstGrave, LastGrave);
            int x = isAlongZ ? (box.X0 + box.X1 + 1) / 2 : (int)MathF.Round(Mth.Lerp(box.X0, box.X1, share));
            int z = isAlongZ ? (int)MathF.Round(Mth.Lerp(box.Z0, box.Z1, share)) : (box.Z0 + box.Z1 + 1) / 2;
            BlockPos pos = new BlockPos(x, _ground - 1, z).Relative(side, NearestGrave + _random.NextInt(GraveSpread));
            if (JoinedTemplate.Find(TowerPools.Get("grave").Pick(_random), pos, side, Direction.UP, TowerJoints.Grave,
                    _random) is { } join && _layout.FindCollision(join.Spot.Box) == null)
                _layout.Add(new YardGrave(join));
        }
    }

    private void LaySoil(IReadOnlyList<BlockPos> posts)
    {
        BlockPos center = _foyer.Box.GetCenter();
        int x0 = center.X;
        int z0 = center.Z;
        int x1 = x0;
        int z1 = z0;
        foreach (BlockPos post in posts)
        {
            x0 = Math.Min(x0, post.X);
            z0 = Math.Min(z0, post.Z);
            x1 = Math.Max(x1, post.X);
            z1 = Math.Max(z1, post.Z);
        }

        Direction wall = _foyer.Join.Source.Top.GetOpposite();
        _layout.Add(new YardSoil(new BoundingBox(
            x0 - YardMargin + (wall.StepX < 0 ? WallGap : 0), _ground,
            z0 - YardMargin + (wall.StepZ < 0 ? WallGap : 0),
            x1 + YardMargin - (wall.StepX > 0 ? WallGap : 0), _ground + Height,
            z1 + YardMargin - (wall.StepZ > 0 ? WallGap : 0)), _foyer.Outward));
    }

    private float RollBetween(float first, float last) => first + _random.NextFloat() * (last - first);

    private BoundingBox MakeBox(BlockPos from, BlockPos to, int padding) =>
        new(Math.Min(from.X, to.X) - padding, _ground, Math.Min(from.Z, to.Z) - padding,
            Math.Max(from.X, to.X) + padding, _ground + Height, Math.Max(from.Z, to.Z) + padding);

    private static BlockPos Between(BlockPos from, BlockPos to, float share) =>
        new((int)MathF.Round(Mth.Lerp(from.X, to.X, share)), from.Y,
            (int)MathF.Round(Mth.Lerp(from.Z, to.Z, share)));
}

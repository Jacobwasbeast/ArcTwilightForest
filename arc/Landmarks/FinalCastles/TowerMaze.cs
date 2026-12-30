using System;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class TowerMaze
{
    private const int FirstDistance = 60;
    private const int FirstDepth = 3;
    private const int DeepestTower = 20;
    private const int EndDistance = 20;
    private const int EndRange = 30;
    private const int LevelRange = 60;
    private const int CastleRange = 128;
    private const int GridBits = 8;
    private const int NearGoal = 12;
    private const int MostTries = 100;
    private const int Berth = 6;
    private const int WorldTop = 255;

    private static readonly Direction[] s_sides = { Direction.North, Direction.South, Direction.East, Direction.West };

    private readonly LandmarkLayout _layout;
    private readonly BlockPos _goal;
    private readonly CastleColour _colour;
    private readonly Func<int, BlockPos, Direction, MazeTower> _makeEnd;
    private readonly int _centerX;
    private readonly int _centerZ;
    private bool _isComplete;

    internal TowerMaze(LandmarkLayout layout, BlockPos goal, CastleColour colour,
        Func<int, BlockPos, Direction, MazeTower> makeEnd)
    {
        _layout = layout;
        _goal = goal;
        _colour = colour;
        _makeEnd = makeEnd;
        BoundingBox keep = layout.Pieces[0].Box;
        _centerX = keep.X0 + CastleRange >> GridBits << GridBits;
        _centerZ = keep.Z0 + CastleRange >> GridBits << GridBits;
    }

    internal void Lay(BlockPos door, Direction facing)
    {
        int before = _layout.Pieces.Count;
        for (int i = 0; i < MostTries && !_isComplete; ++i)
        {
            _layout.Trim(before);
            BlockPos pos = CastlePiece.Step(door, facing, FirstDistance);
            _layout.Add(new CastleBridge(FirstDepth, CastlePiece.Step(door, facing, 1), facing,
                FirstDistance - MazeTower.BridgeGap));
            MazeTower first = MakeTower(FirstDepth, pos, facing);
            _layout.Add(first);
            Extend(first);
        }
    }

    private MazeTower MakeTower(int depth, BlockPos pos, Direction facing) =>
        new(depth, pos, facing, _colour, TowerFloors.Roll(_layout.Random, pos.Y));

    private void Extend(MazeTower tower)
    {
        tower.Dress(_layout);
        if (tower.Depth < DeepestTower)
        {
            if (IsNearGoal(tower, EndRange))
                AddEnd(tower);
            else
                AddNext(tower);
        }

        tower.AddRuin(_layout);
    }

    private void AddEnd(MazeTower tower)
    {
        foreach (Direction facing in ListWays(tower))
        {
            BlockPos door = tower.FindDoor(facing, PickLevelDoor(tower));
            MazeTower end = _makeEnd(tower.Depth + 1, Leave(tower, door, facing, EndDistance), facing);
            if (!tower.TryConnect(_layout, end, door, facing, EndDistance))
                continue;
            _isComplete = true;
            return;
        }
    }

    private void AddNext(MazeTower tower)
    {
        int distance = MazeTower.PickDistance(_layout.Random);
        foreach (Direction facing in ListWays(tower))
        {
            if (facing != tower.Facing && TryAddNext(tower, facing, distance))
                return;
        }

        TryAddNext(tower, tower.Facing, distance);
    }

    private bool TryAddNext(MazeTower tower, Direction facing, int distance)
    {
        int height = IsNearGoal(tower, LevelRange) ? PickLevelDoor(tower) : tower.PickDoorHeight(_layout.Random);
        BlockPos door = tower.FindDoor(facing, height);
        BlockPos pos = Leave(tower, door, facing, distance);
        if (Math.Abs(_centerX - pos.X) >= CastleRange || Math.Abs(_centerZ - pos.Z) >= CastleRange)
            return false;
        MazeTower next = MakeTower(tower.Depth + 1, pos, facing);
        BoundingBox berth = new(next.Box.X0 - Berth, 0, next.Box.Z0 - Berth, next.Box.X1 + Berth, WorldTop,
            next.Box.Z1 + Berth);
        if (_layout.FindCollision(berth) != null)
            return false;
        _layout.Add(next);
        Extend(next);
        tower.AddBridge(_layout, door, facing, distance);
        return true;
    }

    private int PickLevelDoor(MazeTower tower) =>
        tower.Box.Y0 + tower.PickDoorHeight(_layout.Random) - _goal.Y < NearGoal
            ? tower.Height - TowerFloors.Rise - 1
            : 0;

    private Direction[] ListWays(MazeTower tower)
    {
        int alongX = tower.Box.X0 + MazeTower.Radius - _goal.X;
        int alongZ = tower.Box.Z0 + MazeTower.Radius - _goal.Z;
        Direction acrossX = alongX >= 0 ? Direction.North : Direction.South;
        Direction acrossZ = alongZ >= 0 ? Direction.East : Direction.West;
        bool isWide = Math.Abs(alongX) > Math.Abs(alongZ);
        Direction last = Array.Find(s_sides, side => side != acrossX && side != acrossZ &&
            side != tower.Facing.GetOpposite()) ?? tower.Facing;
        return isWide ? new[] { acrossX, acrossZ, last } : new[] { acrossZ, acrossX, last };
    }

    private bool IsNearGoal(MazeTower tower, int range) =>
        Math.Abs(tower.Box.X0 + MazeTower.Radius - _goal.X) < range &&
        Math.Abs(tower.Box.Z0 + MazeTower.Radius - _goal.Z) < range;

    private static BlockPos Leave(MazeTower tower, BlockPos door, Direction facing, int distance) =>
        CastlePiece.Step(tower.Locate(door), facing, distance);
}

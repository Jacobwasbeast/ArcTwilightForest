using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class CastleKeep : CastlePiece
{
    private const int Radius = 24;
    private const int Rise = 120;
    private const int Height = 40;
    private const int Last = 48;
    private const int TowerRise = 3;
    private const int GazeboInset = 24;
    private const int GazeboRise = 1;

    internal CastleKeep(BlockPos start) : base(0, Center(start.Above(Rise), Radius, Height), Direction.South)
    {
    }

    internal void Grow(LandmarkLayout layout)
    {
        layout.Add(new KeepFooting(Depth, Box, Facing));
        layout.Add(new KeepRoof(Depth, Box, Facing));
        CastleFilling.Add(layout, "gazebo", "final_boss", Locate(GazeboInset, Height + GazeboRise, GazeboInset),
            Direction.UP, Facing.GetOpposite());
        AddTowers(layout);
        AddMaze(layout, new BlockPos(Box.X0 - 4, Box.Y1, Box.Z0 - 24), Locate(Last, 0, Radius), Direction.South,
            CastleColour.Yellow, (depth, pos, facing) => new EntranceTower(depth, pos, facing));
        AddMaze(layout, new BlockPos(Box.X1 + 4, Box.Y0, Box.Z1 + 24), Locate(0, 30, Radius), Direction.North,
            CastleColour.Blue, (depth, pos, facing) => new BellTower(depth, pos, facing));
        CastleDungeon.Lay(layout, Locate(18, 1, 18));
        layout.Add(new CastleMural(Depth, Step(Locate(Last, 23, 25), Facing, 1), Direction.South, 35, 30,
            layout.Random));
        layout.Add(new CastleMural(Depth, Step(Locate(Last, 33, 25), Facing, -1), Direction.North, 19, 12,
            layout.Random));
    }

    internal override void Build(PieceCanvas canvas)
    {
        CastleBlocks.BuildHall(canvas, 0, 0, 0, Last, Height, Last);
        KeepGalleries.Build(canvas);
        KeepPillars.Build(canvas);
        canvas.Fill(CastleBlocks.PickWall, 1, 20, 1, 47, 20, 47);
        BuildCell(canvas);
        BuildSmallStairs(canvas);
        BuildSmallStairs(canvas.Turn(Rotation.Clockwise90));
        BuildSmallStairs(canvas.Turn(Rotation.Counterclockwise90));
        BuildLargeStairs(canvas.Turn(Rotation.Clockwise180));
        canvas.Fill(CastleColour.Yellow.Door, Last, 1, 23, Last, 4, 25);
        canvas.Fill(CastleColour.Blue.Door, 0, 31, 23, 0, 34, 25);
    }

    private static void AddMaze(LandmarkLayout layout, BlockPos goal, BlockPos door, Direction facing,
        CastleColour colour, Func<int, BlockPos, Direction, MazeTower> makeEnd) =>
        new TowerMaze(layout, goal, colour, makeEnd).Lay(door, facing);

    private static void BuildCell(PieceCanvas canvas)
    {
        BlockState field = CastleColour.Pink.Field;
        canvas.Fill(field, 12, 1, 12, 24, 10, 12);
        canvas.Fill(field, 12, 1, 24, 24, 10, 24);
        canvas.Fill(field, 12, 1, 12, 12, 10, 24);
        canvas.Fill(field, 24, 1, 12, 24, 10, 24);
        canvas.Fill(field, 13, 10, 12, 23, 10, 24);
        canvas.Fill(CastleColour.Pink.Door, 17, 1, 12, 19, 4, 12);
        canvas.Fill(CastleColour.Pink.Door, 17, 1, 24, 19, 4, 24);
    }

    private static void BuildSmallStairs(PieceCanvas canvas)
    {
        for (int y = 1; y < 4; ++y)
        {
            canvas.Fill(CastleBlocks.Brick, 1, 1, 40 + y, 4, y, 40 + y);
            canvas.Fill(CastleBlocks.MakeStair(Direction.North), 2, y, 40 + y, 3, y, 40 + y);
        }
    }

    private static void BuildLargeStairs(PieceCanvas canvas)
    {
        for (int y = 1; y < 4; ++y)
        {
            canvas.Fill(CastleBlocks.Brick, 2, 1, 38 + y, 6, y, 38 + y);
            canvas.Fill(CastleBlocks.MakeStair(Direction.North), 3, y, 38 + y, 5, y, 38 + y);
        }
    }

    private void AddTowers(LandmarkLayout layout)
    {
        int y = Box.Y0 + TowerRise;
        AddStairTower(layout, new BlockPos(Box.X0, y, Box.Z0), Direction.North);
        var tower = new LargeTower(Depth, new BlockPos(Box.X1, y, Box.Z0), Direction.East);
        layout.Add(tower);
        tower.Dress(layout);
        AddStairTower(layout, new BlockPos(Box.X0, y, Box.Z1), Direction.West);
        AddStairTower(layout, new BlockPos(Box.X1, y, Box.Z1), Direction.South);
    }

    private void AddStairTower(LandmarkLayout layout, BlockPos pos, Direction facing)
    {
        var tower = new StairTower(Depth, pos, facing);
        layout.Add(tower);
        layout.Add(new SmallCrown(Depth, tower.Box, facing));
    }
}

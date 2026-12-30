using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Mazes;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.HedgeMazes;

internal sealed class HedgeMazePiece : LandmarkPiece
{
    private const int Cells = 16;
    private const int RoomCount = Cells / 3;
    private const int RoomGap = 3;
    private const int Radius = 25;
    private const int Rise = 4;
    private const int Depth = 3;
    private const int Height = 7;
    private const int End = Radius * 2;
    private const int GateLow = 24;
    private const int GateHigh = 29;
    private const int RoomSize = 8;
    private const int RareRoll = 4;

    private readonly MazeGrid _grid = new(Cells);
    private readonly List<MazeRoom> _rooms = new();
    private readonly MazeLook _look;
    private readonly long _seed;

    internal HedgeMazePiece(BlockPos start, Random random, MazeLook look) : base(GetBox(start), Direction.South)
    {
        _look = look;
        while (!_grid.IsFilled())
        {
            _grid.Clear();
            _rooms.Clear();
            for (int i = 0; i < RoomCount; ++i)
                MazeRoom.Pick(_rooms, Cells, RoomGap, random);
            _grid.CarveRooms(_rooms);
            _grid.CarvePassages(random);
        }

        _grid.CarveExits();
        _seed = random.NextLong();
    }

    internal override BeardKind Beard => BeardKind.Box;

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Fill(GameBlocks.GrassBlock.DefaultBlockState, 0, -1, 0, End, -1, End);
        LightGates(canvas);
        new MazeBuilder(canvas, _grid, _look, 1, 0, 1).Build();
        for (int i = 0; i < _rooms.Count; ++i)
            FillRoom(canvas, new Random(_seed + i), _rooms[i].X * 3 + 3, _rooms[i].Z * 3 + 3);
    }

    private static BoundingBox GetBox(BlockPos start)
    {
        int x = start.X + 1;
        int y = start.Y + Rise;
        int z = start.Z + 1;
        return new BoundingBox(x - Radius, y - Depth, z - Radius, x + Radius, y + Height, z + Radius);
    }

    private static void LightGates(PieceCanvas canvas)
    {
        foreach (int side in stackalloc[] { GateLow, GateHigh })
        {
            canvas.Set(GetLantern(Direction.East), 0, 0, side);
            canvas.Set(GetLantern(Direction.West), End, 0, side);
            canvas.Set(GetLantern(Direction.South), side, 0, 0);
            canvas.Set(GetLantern(Direction.North), side, 0, End);
        }
    }

    private static void FillRoom(PieceCanvas canvas, Random random, int x, int z)
    {
        PlaceLantern(canvas, random, x, z);
        if (random.NextInt(RareRoll) == 0)
            PlaceLantern(canvas, random, x, z);
        ulong mob = random.NextInt(3) switch
        {
            1 => TwilightMonsters.SwarmSpider.GameType,
            2 => TwilightMonsters.HostileWolf.GameType,
            _ => TwilightMonsters.HedgeSpider.GameType
        };
        canvas.SetSpawner(mob, Scatter(random, x), 0, Scatter(random, z));
        PlaceChest(canvas, random, x, z, "hedge_maze");
        if (random.NextInt(RareRoll) == 0)
            PlaceChest(canvas, random, x, z, "hedge_cloth");
    }

    private static void PlaceLantern(PieceCanvas canvas, Random random, int x, int z)
    {
        int spotX = Scatter(random, x);
        int spotZ = Scatter(random, z);
        canvas.Set(GetLantern(Direction.From2DDataValue(random.NextInt(4))), spotX, 0, spotZ);
    }

    private static void PlaceChest(PieceCanvas canvas, Random random, int x, int z, string loot)
    {
        int spotX = Scatter(random, x);
        int spotZ = Scatter(random, z);
        int alongX = x - spotX;
        int alongZ = z - spotZ;
        Direction facing = Math.Abs(alongX) > Math.Abs(alongZ)
            ? alongX < 0 ? Direction.West : Direction.East
            : alongZ < 0
                ? Direction.North
                : Direction.South;
        canvas.PlaceChest(loot, facing, canvas.Find(spotX, 0, spotZ));
    }

    private static int Scatter(Random random, int middle) => middle + random.NextInt(RoomSize) - RoomSize / 2;

    private static BlockState GetLantern(Direction facing) => GameBlocks.JackOLantern.DefaultBlockState.SetValue(
        ConsolesForever.Blocks.HorizontalDirectionalBlock.FacingProperty, facing);
}

using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Mazes;

internal sealed class MazeGrid
{
    internal const int Outside = int.MinValue;
    internal const int Wall = 0;
    internal const int Door = 6;

    private const int Visited = 1;
    private const int Passage = 2;
    private const int Room = 5;
    private const int RoomReach = 2;
    private const int RoomExit = 3;

    private readonly int[] _spots;

    internal MazeGrid(int cells)
    {
        Cells = cells;
        Width = cells * 2 + 1;
        _spots = new int[Width * Width];
    }

    internal int Cells { get; }
    internal int Width { get; }

    internal int Get(int x, int z) =>
        x < 0 || x >= Width || z < 0 || z >= Width ? Outside : _spots[z * Width + x];

    internal bool HasWall(int cellX, int cellZ, int stepX, int stepZ) =>
        Get(cellX * 2 + 1 + stepX, cellZ * 2 + 1 + stepZ) == Wall;

    internal bool HasRoomExit(MazeRoom room, Direction side)
    {
        int spot = Get(room.X * 2 + 1 + side.StepX * RoomExit, room.Z * 2 + 1 + side.StepZ * RoomExit);
        return spot != Wall && spot != Outside;
    }

    internal bool IsOnEdge(int x, int z) => x == 0 || z == 0 || x == Width - 1 || z == Width - 1;

    internal void Clear() => Array.Clear(_spots);

    internal bool IsFilled()
    {
        for (int x = 0; x < Cells; ++x)
        for (int z = 0; z < Cells; ++z)
        {
            if (GetCell(x, z) == Wall)
                return false;
        }

        return true;
    }

    internal void CarveRooms(List<MazeRoom> rooms)
    {
        foreach (MazeRoom room in rooms)
            CarveRoom(room.X * 2 + 1, room.Z * 2 + 1);
    }

    internal void CarveExits()
    {
        int middle = Width / 2 + 1;
        Put(middle, 0, Room);
        Put(middle, Width - 1, Room);
        Put(0, middle, Room);
        Put(Width - 1, middle, Room);
    }

    internal void Open(int x0, int z0, int x1, int z1)
    {
        for (int x = x0; x <= x1; ++x)
        for (int z = z0; z <= z1; ++z)
            Put(x, z, Room);
    }

    internal void SetDoor(int x, int z) => Put(x, z, Door);

    internal void CarvePassages(Random random, float doorChance = 0.0f, int startX = 0, int startZ = 0)
    {
        var trail = new Stack<(int X, int Z)>();
        trail.Push((startX, startZ));
        Put(startX * 2 + 1, startZ * 2 + 1, Visited);
        while (trail.Count > 0)
        {
            (int x, int z) = trail.Peek();
            int ways = CountWays(x, z);
            if (ways == 0)
            {
                trail.Pop();
                continue;
            }

            (int stepX, int stepZ) = PickWay(x, z, random.NextInt(ways));
            Put(x * 2 + 1 + stepX, z * 2 + 1 + stepZ, random.NextFloat() <= doorChance ? Door : Passage);
            Put((x + stepX) * 2 + 1, (z + stepZ) * 2 + 1, Visited);
            trail.Push((x + stepX, z + stepZ));
        }
    }

    private static (int X, int Z) GetStep(int way) => way switch
    {
        0 => (1, 0),
        1 => (-1, 0),
        2 => (0, 1),
        _ => (0, -1)
    };

    private int CountWays(int x, int z)
    {
        int ways = 0;
        for (int way = 0; way < 4; ++way)
        {
            (int stepX, int stepZ) = GetStep(way);
            if (GetCell(x + stepX, z + stepZ) == Wall)
                ++ways;
        }

        return ways;
    }

    private (int X, int Z) PickWay(int x, int z, int pick)
    {
        for (int way = 0;; ++way)
        {
            (int stepX, int stepZ) = GetStep(way);
            if (GetCell(x + stepX, z + stepZ) == Wall && pick-- == 0)
                return (stepX, stepZ);
        }
    }

    private void CarveRoom(int x, int z)
    {
        for (int stepX = -RoomReach; stepX <= RoomReach; ++stepX)
        for (int stepZ = -RoomReach; stepZ <= RoomReach; ++stepZ)
            Put(x + stepX, z + stepZ, Room);

        for (int way = 0; way < 4; ++way)
        {
            (int stepX, int stepZ) = GetStep(way);
            if (Get(x + stepX * (RoomExit + 1), z + stepZ * (RoomExit + 1)) != Outside)
                Put(x + stepX * RoomExit, z + stepZ * RoomExit, Room);
        }
    }

    private int GetCell(int x, int z) => Get(x * 2 + 1, z * 2 + 1);

    private void Put(int x, int z, int value)
    {
        if (Get(x, z) != Outside)
            _spots[z * Width + x] = value;
    }
}

using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Mazes;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class LabyrinthFloor : LandmarkPiece
{
    private const int Cells = 22;
    private const int CellWidth = 5;
    private const int Radius = Cells * CellWidth / 2;
    private const int Diameter = Cells * CellWidth;
    private const int Height = 5;
    private const int RoomCount = 7;
    private const int ExitGap = 7;
    private const int RoomGap = 4;
    private const int RoomShift = 4;

    private readonly MazeGrid _grid = new(Cells);
    private readonly List<MazeRoom> _rooms = new();
    private readonly bool _isDeep;

    internal LabyrinthFloor(BlockPos middle, bool isDeep, int entranceX, int entranceZ, Random random)
        : base(new BoundingBox(middle.X - Radius, middle.Y, middle.Z - Radius, middle.X - Radius + Diameter + 2,
            middle.Y + Height, middle.Z - Radius + Diameter + 2), Direction.South)
    {
        _isDeep = isDeep;
        _rooms.Add(new MazeRoom(entranceX, entranceZ));
        for (int i = 1; i < RoomCount; ++i)
            MazeRoom.Pick(_rooms, Cells, i == 1 ? ExitGap : RoomGap, random);
        _grid.CarveRooms(_rooms);
        _grid.CarvePassages(random);
    }

    internal IReadOnlyList<MazeRoom> Rooms => _rooms;

    internal void Furnish(LandmarkLayout layout)
    {
        for (int i = 0; i < _rooms.Count; ++i)
        {
            MazeRoom room = _rooms[i];
            var corner = new BlockPos(Box.X0 + room.X * CellWidth - RoomShift, Box.Y0,
                Box.Z0 + room.Z * CellWidth - RoomShift);
            layout.Add(new LabyrinthRoom(corner, _grid, room, RoomKinds.Pick(i, _isDeep), layout.Random));
        }

        for (int x = 0; x < Cells; ++x)
        for (int z = 0; z < Cells; ++z)
            AddNook(layout, x, z);
    }

    internal override void Build(PieceCanvas canvas)
    {
        if (_isDeep)
            canvas.Shell(GameBlocks.Bedrock.DefaultBlockState, GameBlocks.Air.DefaultBlockState, 0, -1, 0,
                Diameter + 2, Height + 1, Diameter + 2);
        canvas.Clear(1, 1, 1, Diameter, Height - 1, Diameter);
        canvas.Shell(LabyrinthBlocks.Plain, LabyrinthBlocks.Plain, 1, Height, 1, Diameter + 1, Height, Diameter + 1,
            !_isDeep);
        canvas.Fill(LabyrinthBlocks.Mosaic, 1, 0, 1, Diameter + 1, 0, Diameter + 1);
        var look = new MazeLook
        {
            CorridorWidth = CellWidth - 1, Tall = 2, HeadHeight = 1, RootDepth = 1, Wall = LabyrinthBlocks.PickWall,
            Head = LabyrinthBlocks.Decorative, Root = LabyrinthBlocks.Decorative, Pillar = LabyrinthBlocks.Cut
        };
        new MazeBuilder(canvas, _grid, look, 1, 2, 1).Build();
    }

    private void AddNook(LandmarkLayout layout, int x, int z)
    {
        bool isWest = IsOpen(x, z, -1, 0);
        bool isEast = IsOpen(x, z, 1, 0);
        bool isNorth = IsOpen(x, z, 0, -1);
        bool isSouth = IsOpen(x, z, 0, 1);
        int ways = (isWest ? 1 : 0) + (isEast ? 1 : 0) + (isNorth ? 1 : 0) + (isSouth ? 1 : 0);
        Nook nook = null;
        Direction facing = null;
        if (ways == 1)
        {
            facing = isWest ? Direction.East : isEast ? Direction.West : isNorth ? Direction.South : Direction.North;
            nook = Nooks.PickDeadEnd(layout.Random, _isDeep);
        }
        else if (isWest && isEast && !isNorth && !isSouth && IsStraight(x, z, 1, 0))
        {
            facing = Direction.West;
            nook = Nooks.PickCorridor(layout.Random, _isDeep);
        }
        else if (isNorth && isSouth && !isWest && !isEast && IsStraight(x, z, 0, 1))
        {
            facing = Direction.South;
            nook = Nooks.PickCorridor(layout.Random, _isDeep);
        }

        if (nook != null)
            layout.Add(new LabyrinthNook(new BlockPos(Box.X0 + x * CellWidth + 1, Box.Y0,
                Box.Z0 + z * CellWidth + 1), facing, nook));
    }

    private bool IsStraight(int x, int z, int stepX, int stepZ)
    {
        return !IsOpen(x - stepX, z - stepZ, stepZ, stepX) && !IsOpen(x - stepX, z - stepZ, -stepZ, -stepX) &&
               !IsOpen(x + stepX, z + stepZ, stepZ, stepX) && !IsOpen(x + stepX, z + stepZ, -stepZ, -stepX);
    }

    private bool IsOpen(int x, int z, int stepX, int stepZ) => !_grid.HasWall(x, z, stepX, stepZ);
}

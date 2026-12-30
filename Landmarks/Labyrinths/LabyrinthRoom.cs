using ArcTwilightForest.Landmarks.Mazes;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class LabyrinthRoom : LandmarkPiece
{
    private const int Size = 15;
    private const int Height = 4;

    private readonly RoomKind _kind;
    private readonly bool[] _exits = new bool[4];

    internal LabyrinthRoom(BlockPos corner, MazeGrid grid, MazeRoom room, RoomKind kind, Random random)
        : base(new BoundingBox(corner.X, corner.Y, corner.Z, corner.X + Size, corner.Y + Height, corner.Z + Size),
            kind.IsStraight ? Direction.South : Direction.From2DDataValue(random.NextInt(4)))
    {
        _kind = kind;
        for (int side = 0; side < _exits.Length; ++side)
            _exits[side] = grid.HasRoomExit(room, Direction.From2DDataValue(side));
    }

    internal override int SpawnList => _kind.SpawnList;

    internal override void Build(PieceCanvas canvas)
    {
        if (_kind.HasFloor)
        {
            canvas.Cover(LabyrinthBlocks.Border, 1, 0, 1, Size - 1, 0, Size - 1);
            canvas.Cover(LabyrinthBlocks.Mosaic, 2, 0, 2, Size - 2, 0, Size - 2);
        }

        if (_kind.HasGates)
            BuildGates(canvas.Within(Box, Direction.South));
        _kind.Decorate?.Invoke(canvas);
    }

    private void BuildGates(PieceCanvas canvas)
    {
        for (int side = 0; side < _exits.Length; ++side)
        {
            if (!_exits[side])
                continue;
            Direction facing = Direction.From2DDataValue(side);
            BuildGate(canvas, facing, 6, 9, Height, true);
            if (!_kind.IsSealed)
                BuildGate(canvas, facing, 7, 8, Height - 1, false);
        }
    }

    private static void BuildGate(PieceCanvas canvas, Direction side, int low, int high, int top, bool isFence)
    {
        int x0 = side.StepX == 0 ? low : side.StepX > 0 ? Size : 0;
        int z0 = side.StepZ == 0 ? low : side.StepZ > 0 ? Size : 0;
        int x1 = side.StepX == 0 ? high : x0;
        int z1 = side.StepZ == 0 ? high : z0;
        if (isFence)
            canvas.Fill(LabyrinthBlocks.Fence, x0, 1, z0, x1, top, z1);
        else
            canvas.Clear(x0, 1, z0, x1, top, z1);
    }
}

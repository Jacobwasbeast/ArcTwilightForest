using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal abstract class StrongholdPiece : LandmarkPiece
{
    private const int AlwaysAbove = 17;
    private const int AlwaysBelow = 11;

    private readonly List<BlockPos> _doors = new();

    protected StrongholdPiece(int depth, BoundingBox box, Direction facing) : base(box, facing) => Depth = depth;

    internal int Depth { get; }
    internal override BeardKind Beard => BeardKind.Bury;

    internal BlockPos Locate(int x, int y, int z) => PieceCanvas.Locate(Box, Facing, x, y, z);

    internal virtual void Grow(StrongholdGrowth growth)
    {
    }

    internal void AddDoorBefore(Rotation turn, int x, int y, int z)
    {
        Direction back = turn.Rotate(Direction.North);
        AddDoor(x + back.StepX, y, z + back.StepZ);
    }

    internal bool BreakIn(BlockPos pos)
    {
        bool isOnSideX = pos.X == Box.X0 || pos.X == Box.X1;
        bool isOnSideZ = pos.Z == Box.Z0 || pos.Z == Box.Z1;
        if (isOnSideX == isOnSideZ)
            return false;
        BlockPos door = PieceCanvas.Measure(Box, Facing, pos);
        AddDoor(door.X, door.Y, door.Z);
        return true;
    }

    protected void AddDoor(int x, int y, int z) => _doors.Add(new BlockPos(x, y, z));

    protected void BuildDoors(PieceCanvas canvas)
    {
        foreach (BlockPos door in _doors)
        {
            bool isOnSide = door.X == 0 || door.X == GetWidth();
            BuildDoor(canvas, door, isOnSide ? 0 : 1, isOnSide ? 1 : 0);
        }
    }

    protected virtual void BuildDoor(PieceCanvas canvas, BlockPos door, int stepX, int stepZ)
    {
        canvas.Fill(StrongholdBlocks.Fence, door.X - stepX * 2, door.Y, door.Z - stepZ * 2, door.X + stepX * 2,
            door.Y + 3, door.Z + stepZ * 2);
        canvas.Clear(door.X - stepX, door.Y, door.Z - stepZ, door.X + stepX, door.Y + 3, door.Z + stepZ);
    }

    protected static bool EntersBelow(BlockPos entry)
    {
        return entry.Y <= AlwaysAbove && (entry.Y < AlwaysBelow || (entry.Z & 1) == 0);
    }

    protected static BoundingBox Frame(BlockPos entry, Direction facing, int left, int down, int width, int height,
        int length)
    {
        int y0 = entry.Y - down;
        int y1 = y0 + height - 1;
        int right = width - 1 - left;
        int far = length - 1;
        if (facing == Direction.South)
            return new BoundingBox(entry.X - left, y0, entry.Z, entry.X + right, y1, entry.Z + far);
        if (facing == Direction.West)
            return new BoundingBox(entry.X - far, y0, entry.Z - left, entry.X, y1, entry.Z + right);
        return facing == Direction.North
            ? new BoundingBox(entry.X - right, y0, entry.Z - far, entry.X + left, y1, entry.Z)
            : new BoundingBox(entry.X, y0, entry.Z - right, entry.X + far, y1, entry.Z + left);
    }

    private int GetWidth() => (Facing.StepX == 0 ? Box.GetXSpan() : Box.GetZSpan()) - 1;
}

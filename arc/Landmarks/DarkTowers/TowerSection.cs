using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal abstract class TowerSection : TowerPiece
{
    private const long ColumnSalt = 321534781L;
    private const long RowSalt = 756839L;
    private const int DoorDrop = 4;
    private const int LowestWing = 8;
    private const int HighestWing = 250;
    private const int HeightStep = 4;

    private readonly List<TowerDoor> _doors = new();

    protected TowerSection(int depth, BlockPos corner, Direction facing, int size, int height)
        : base(depth, Frame(corner, facing, size, height), facing)
    {
        Size = size;
        Height = height;
    }

    internal int Size { get; }
    internal int Height { get; }
    protected virtual int DoorDepth => DoorDrop;

    internal abstract void Grow(LandmarkLayout layout);

    protected static int RoundHeight(int height) => height / HeightStep * HeightStep + 1;

    protected Random MakeRandom(Level level) =>
        new(level.GetSeed() + Box.X0 * ColumnSalt ^ Box.Z0 * RowSalt);

    protected BlockPos FindDoor(Rotation turn) => FindDoor(turn, Height - DoorDepth);

    protected BlockPos FindLowDoor(Rotation turn) => FindDoor(turn, 1);

    protected void AddDoor(BlockPos pos, TowerDoorKind kind = TowerDoorKind.Vanishing) =>
        _doors.Add(new TowerDoor(pos, kind));

    protected bool TryAddWing(LandmarkLayout layout, Rotation turn, BlockPos door, int size, int height)
    {
        Direction facing = turn.Rotate(Facing);
        BlockPos corner = FindCornerBehind(door, TowerBridge.Width, facing);
        if (height < LowestWing || corner.Y + height > HighestWing)
            return false;
        var bridge = new TowerBridge(Depth, corner, facing);
        var wing = new WingTower(Depth, bridge.FindNextCorner(size), facing, size, height);
        if (layout.FindCollision(bridge.Box) != null || layout.FindCollision(wing.Box) != null)
            return false;
        layout.Add(bridge);
        layout.Add(wing);
        wing.Grow(layout);
        AddDoor(door);
        return true;
    }

    protected TowerBridge AddBridge(LandmarkLayout layout, Rotation turn, BlockPos door,
        TowerDoorKind kind = TowerDoorKind.Vanishing)
    {
        Direction facing = turn.Rotate(Facing);
        var bridge = new TowerBridge(Depth, FindCornerBehind(door, TowerBridge.Width, facing), facing);
        layout.Add(bridge);
        AddDoor(door, kind);
        return bridge;
    }

    protected void TryAddBalcony(LandmarkLayout layout, Rotation turn, BlockPos door)
    {
        Direction facing = turn.Rotate(Facing);
        var balcony = new TowerBalcony(Depth, FindCornerBehind(door, TowerBalcony.Width, facing), facing);
        if (layout.FindCollision(balcony.Box) != null)
            return;
        layout.Add(balcony);
        AddDoor(door, TowerDoorKind.Reappearing);
    }

    protected bool IsDeadEnd()
    {
        int ways = 0;
        foreach (TowerDoor door in _doors)
        {
            if (door.Kind != TowerDoorKind.Reappearing)
                ++ways;
        }

        return ways <= 1;
    }

    protected void BuildDoors(PieceCanvas canvas)
    {
        foreach (TowerDoor door in _doors)
        {
            bool isOnSide = door.Pos.X == 0 || door.Pos.X == Size - 1;
            BuildDoor(canvas, door, isOnSide ? 0 : 1, isOnSide ? 1 : 0);
        }
    }

    private static void BuildDoor(PieceCanvas canvas, TowerDoor door, int stepX, int stepZ)
    {
        (int x, int y, int z) = (door.Pos.X, door.Pos.Y, door.Pos.Z);
        canvas.Fill(TowerBlocks.Encased, x - stepX * 2, y - 1, z - stepZ * 2, x + stepX * 2, y + 3, z + stepZ * 2);
        BlockState filling = door.Kind == TowerDoorKind.Reappearing ? TowerBlocks.Reappearing : TowerBlocks.Vanishing;
        canvas.Fill(filling, x - stepX, y, z - stepZ, x + stepX, y + 2, z + stepZ);
        if (door.Kind != TowerDoorKind.Locked)
            return;
        foreach (int lockY in new[] { y, y + 2 })
        {
            canvas.Set(TowerBlocks.Locked, x + stepX, lockY, z + stepZ);
            canvas.Set(TowerBlocks.Locked, x - stepX, lockY, z - stepZ);
        }
    }

    private BlockPos FindDoor(Rotation turn, int y)
    {
        int middle = Size / 2;
        int last = Size - 1;
        if (turn == Rotation.None)
            return new BlockPos(last, y, middle);
        if (turn == Rotation.Clockwise180)
            return new BlockPos(0, y, middle);
        return new BlockPos(middle, y, turn == Rotation.Clockwise90 ? last : 0);
    }
}

using System.Collections.Generic;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal abstract class PalaceTower : TowerPiece
{
    internal const int Width = 11;

    protected const int FloorHeight = 10;

    private const int HighestBlock = 255;

    private readonly List<BlockPos> _doors = new();

    protected PalaceTower(int depth, BlockPos corner, Direction facing, int size, int height)
        : base(depth, Frame(corner, facing, size, height), facing)
    {
        Size = size;
        Height = height;
    }

    internal int Size { get; }
    internal int Height { get; }

    protected IReadOnlyList<BlockPos> Doors => _doors;
    protected bool IsDeadEnd => _doors.Count == 1;
    protected bool IsGrounded { get; set; }

    internal override void Build(PieceCanvas canvas)
    {
        int last = Size - 1;
        canvas.Shell(PalaceBlocks.Wall, GameBlocks.Air.DefaultBlockState, 0, 0, 0, last, Height - 1, last);
        if (IsGrounded)
            BuildFoundation(canvas);
        BuildInside(canvas);
        foreach (BlockPos door in _doors)
        {
            canvas.Clear(door.X, door.Y, door.Z, door.X, door.Y + 1, door.Z);
            canvas.Cover(PalaceBlocks.Planks, door.X, door.Y + 2, door.Z, door.X, door.Y + 2, door.Z);
        }
    }

    protected abstract void BuildInside(PieceCanvas canvas);

    protected void AddDoor(BlockPos door) => _doors.Add(door);

    protected void ClearDoors() => _doors.Clear();

    protected void AddRoof(LandmarkLayout layout)
    {
        var roof = new PalaceRoof(this);
        if (roof.Box.Y1 <= HighestBlock && layout.FindCollision(roof.Box) == this)
            layout.Add(roof);
    }

    protected bool IsFree(LandmarkLayout layout, BoundingBox box)
    {
        LandmarkPiece obstacle = layout.FindCollision(box);
        return box.Y1 <= HighestBlock && (obstacle == null || obstacle == this);
    }

    protected bool Overlaps(LandmarkPiece piece) =>
        piece != this && Box.X0 < piece.Box.X1 && piece.Box.X0 < Box.X1 &&
        Box.Z0 < piece.Box.Z1 && piece.Box.Z0 < Box.Z1;

    private void BuildFoundation(PieceCanvas canvas)
    {
        for (int x = 0; x < Size; ++x)
        for (int z = 0; z < Size; ++z)
            canvas.FillDown(PalaceBlocks.Wall, x, -1, z);
    }
}

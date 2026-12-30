using System;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal class PalaceWing : PalaceTower
{
    private const int Deepest = 5;
    private const int BossDepth = 4;
    private const int Reach = 27;
    private const int HeadRoom = 16;
    private const int LowestHeight = 2;

    private int _treasureFloor = -1;
    private PalaceFloors _floors;

    internal PalaceWing(int depth, BlockPos corner, Direction facing, int height)
        : this(depth, corner, facing, Width, height)
    {
    }

    protected PalaceWing(int depth, BlockPos corner, Direction facing, int size, int height)
        : base(depth, corner, facing, size, height)
    {
    }

    protected virtual bool CanBeGrounded => true;

    internal void Grow(LandmarkLayout layout, PalaceKeep keep)
    {
        AddDoor(new BlockPos(0, 1, Size / 2));
        IsGrounded = CanBeGrounded && StandsAlone(layout) && (Depth == 0 || layout.Random.NextBoolean());
        AddRoof(layout);
        layout.Add(IsGrounded ? new PalaceFooting(this, layout) : new PalaceBeard(this));
        if (Depth < Deepest)
            GrowWings(layout, keep);
        int floors = Height / FloorHeight;
        if (floors > 1)
            _treasureFloor = layout.Random.NextInt(floors - 1);
    }

    protected override void BuildInside(PieceCanvas canvas)
    {
        _floors ??= new PalaceFloors(MakeRandom(canvas.Level), Height / FloorHeight, Doors);
        _floors.Build(canvas, Facing, _treasureFloor, IsDeadEnd);
    }

    private void GrowWings(LandmarkLayout layout, PalaceKeep keep)
    {
        Random random = layout.Random;
        Rotation first = Rotation.Values[random.NextInt(Rotation.Values.Length)];
        foreach (Rotation step in Rotation.Values)
        {
            Rotation turn = first.GetRotated(step);
            BlockPos door = PickDoor(random, turn);
            if (Depth == BossDepth && !keep.HasBossTower)
            {
                keep.HasBossTower = TryAddBossTower(layout, turn, door);
                continue;
            }

            int height = (random.NextInt(2) + random.NextInt(2) + LowestHeight) * FloorHeight + 1;
            TryAddWing(layout, keep, turn, door, height);
        }
    }

    private void TryAddWing(LandmarkLayout layout, PalaceKeep keep, Rotation turn, BlockPos door, int height)
    {
        Direction facing = turn.Rotate(Facing);
        BlockPos corner = FindCornerBehind(door, Width, facing);
        BlockPos middle = keep.Box.GetCenter();
        if (Math.Abs(corner.X - middle.X) > Reach || Math.Abs(corner.Z - middle.Z) > Reach)
            return;
        var wing = new PalaceWing(Depth + 1, corner, facing, height);
        BoundingBox box = wing.Box;
        if (!IsFree(layout, new BoundingBox(box.X0, box.Y0 - HeadRoom, box.Z0, box.X1, box.Y1 + HeadRoom, box.Z1)))
            return;
        foreach (LandmarkPiece piece in layout.Pieces)
        {
            if (piece is PalaceEntrance or PalaceBridge && Overlaps(piece))
                return;
        }

        layout.Add(wing);
        wing.Grow(layout, keep);
        AddDoor(door);
    }

    private bool TryAddBossTower(LandmarkLayout layout, Rotation turn, BlockPos door)
    {
        Direction facing = turn.Rotate(Facing);
        var tower = new QueenTower(Depth + 1, FindCornerBehind(door, QueenTower.Breadth, facing), facing);
        if (!IsFree(layout, tower.Box))
            return false;
        layout.Add(tower);
        tower.Grow(layout, null);
        AddDoor(door);
        return true;
    }

    private BlockPos PickDoor(Random random, Rotation turn)
    {
        int last = Size - 1;
        int along = 1 + random.NextInt(Size - 2);
        int y = FloorHeight + 1 + random.NextInt(Height / FloorHeight - 1) * FloorHeight;
        if (turn == Rotation.None)
            return new BlockPos(last, y, along);
        if (turn == Rotation.Clockwise180)
            return new BlockPos(0, y, along);
        return new BlockPos(along, y, turn == Rotation.Clockwise90 ? last : 0);
    }

    private bool StandsAlone(LandmarkLayout layout)
    {
        foreach (LandmarkPiece piece in layout.Pieces)
        {
            if (Overlaps(piece))
                return false;
        }

        return true;
    }
}

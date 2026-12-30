using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceEntrance : PalaceTower
{
    private const int BeamHeight = 5;

    internal PalaceEntrance(int depth, BlockPos corner, Direction facing)
        : base(depth, corner, facing, Width, FloorHeight + 1) => IsGrounded = true;

    internal void Grow(LandmarkLayout layout)
    {
        int last = Size - 1;
        int middle = Size / 2;
        AddDoor(new BlockPos(last, 1, middle));
        AddStairs(layout, Rotation.Clockwise180, new BlockPos(0, 1, middle));
        AddStairs(layout, Rotation.Counterclockwise90, new BlockPos(middle, 1, 0));
        AddStairs(layout, Rotation.Clockwise90, new BlockPos(middle, 1, last));
        AddRoof(layout);
    }

    protected override void BuildInside(PieceCanvas canvas)
    {
        PalaceRooms.BuildBeams(canvas, BeamHeight);
        canvas.Clear(3, BeamHeight, 3, 7, BeamHeight, 7);
        PalaceRooms.BuildPillars(canvas, BeamHeight, FloorHeight);
    }

    private void AddStairs(LandmarkLayout layout, Rotation turn, BlockPos door)
    {
        Direction facing = turn.Rotate(Facing);
        AddDoor(door);
        layout.Add(new PalaceStairs(Depth + 1, FindCornerBehind(door, Size, facing), facing, Size));
    }
}

using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class EntranceTower : TowerSection
{
    internal const int Width = 9;

    internal EntranceTower(BlockPos corner, Direction facing, int height) : base(0, corner, facing, Width, height)
    {
    }

    internal override BeardKind Beard => BeardKind.Box;
    internal override int GroundDelta => 1;

    internal override void Grow(LandmarkLayout layout)
    {
        AddDoor(FindLowDoor(Rotation.Clockwise180));
        AddDoor(FindLowDoor(Rotation.Clockwise90), TowerDoorKind.Reappearing);
        AddDoor(FindLowDoor(Rotation.Counterclockwise90), TowerDoorKind.Reappearing);
    }

    internal override void Build(PieceCanvas canvas)
    {
        TowerWalls.Build(canvas, Size, Height);
        TowerWalls.BuildFoundation(canvas, Size);
        BuildDoors(canvas);
    }
}

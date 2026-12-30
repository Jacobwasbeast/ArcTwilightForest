using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class EntranceBase : MazeTower
{
    internal EntranceBase(int depth, BlockPos pos, Direction facing, TowerFloors floors)
        : base(depth, pos, facing, CastleColour.Yellow, floors)
    {
    }

    protected override bool HasRoofStairs => false;

    internal override void Dress(LandmarkLayout layout)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            BlockPos door = FindDoor(side, 0);
            OpenDoor(door, side);
            layout.Add(new EntranceStairs(Depth, Locate(door).Above(), side));
        }
    }
}

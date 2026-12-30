using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class EntranceSide : MazeTower
{
    internal EntranceSide(int depth, BlockPos pos, Direction facing, TowerFloors floors)
        : base(depth, pos, facing, CastleColour.Yellow, floors) =>
        OpenDoor(FindDoor(facing.GetOpposite(), 0), facing.GetOpposite());

    internal override void Dress(LandmarkLayout layout)
    {
        layout.Add(new TowerFooting(Depth, Box, Facing, layout.Ground));
        layout.Add(new PeakedRoof(Depth, Box, Facing));
    }
}

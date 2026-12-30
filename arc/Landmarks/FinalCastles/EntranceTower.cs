using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class EntranceTower : MazeTower
{
    private const int Distance = 20;
    private const int LowestFloor = 159;

    private static readonly TowerFloors s_floors = new(3, 2);

    internal EntranceTower(int depth, BlockPos pos, Direction facing)
        : base(depth, pos, facing, CastleColour.Yellow, s_floors)
    {
    }

    internal override void Dress(LandmarkLayout layout)
    {
        layout.Add(new TowerFooting(Depth, Box, Facing, layout.Ground));
        layout.Add(new PeakedRoof(Depth, Box, Facing));
        int missing = Math.Max(0, (Box.Y0 - LowestFloor) / TowerFloors.Rise);
        int below = missing / 2;
        int beside = missing - below;
        Direction facing = AddSideTower(layout, beside + 1);
        int drop = beside * TowerFloors.Rise;
        var foot = new BlockPos(Box.X0 + Radius, Box.Y0 - drop, Box.Z0 + Radius);
        var entrance = new EntranceBase(Depth + 1, foot, facing.GetOpposite(), new TowerFloors(below + 1, below));
        layout.Add(entrance);
        entrance.Dress(layout);
        BlockPos door = Locate(FindDoor(facing, -drop));
        layout.Add(new CastleBridge(Depth, Step(door, facing, 1), facing, Distance - BridgeGap));
    }

    private Direction AddSideTower(LandmarkLayout layout, int floors)
    {
        foreach (Direction facing in new[] { Facing.GetClockWise(), Facing.GetCounterClockWise(), Facing })
        {
            BlockPos door = FindDoor(facing, 0);
            var tower = new EntranceSide(Depth + 1, Step(Locate(door), facing, Distance), facing,
                new TowerFloors(floors, floors - 1));
            if (TryConnect(layout, tower, door, facing, Distance))
                return facing;
        }

        return Facing;
    }
}

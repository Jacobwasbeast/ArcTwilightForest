using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceKeep : PalaceWing
{
    private const int LowestHeight = 31;
    private const int HeightSteps = 3;
    private const int ShortestBridge = 30;
    private const int BridgeRange = 20;
    private const int MostTries = 1000;

    internal PalaceKeep(BlockPos corner, Random random)
        : base(0, corner, Direction.North, LowestHeight + random.NextInt(HeightSteps) * FloorHeight)
    {
    }

    internal bool HasBossTower { get; set; }

    internal void Grow(LandmarkLayout layout)
    {
        for (int i = 0; i < MostTries && !HasBossTower; ++i)
        {
            ClearDoors();
            layout.Clear();
            layout.Add(this);
            GrowEntrance(layout);
            Grow(layout, this);
        }
    }

    private void GrowEntrance(LandmarkLayout layout)
    {
        int length = ShortestBridge + layout.Random.NextInt(BridgeRange);
        var door = new BlockPos(0, 1, Size / 2);
        Direction outward = Facing.GetOpposite();
        layout.Add(new PalaceBridge(Depth + 1, FindCornerBehind(door, PalaceBridge.Width, outward), outward, length));
        var entrance = new PalaceEntrance(Depth + 1, FindCornerBehind(door.Offset(-length, 0, 0), Width, Facing),
            Facing);
        layout.Add(entrance);
        entrance.Grow(layout);
    }
}

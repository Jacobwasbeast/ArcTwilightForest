using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class RuinedPassage : StrongholdPiece
{
    private readonly RuinExits _exits;

    internal RuinedPassage(int depth, Direction facing, BlockPos entry, RuinExits exits)
        : base(depth, Frame(entry, facing, 2, 1, 5, 5, HasExit(exits, RuinExits.Ahead) ? 9 : 5), facing) =>
        _exits = exits;

    internal override bool IsGuarded => false;

    internal override BeardKind Beard => BeardKind.None;
    internal override int SpawnList => -1;

    internal override void Grow(StrongholdGrowth growth)
    {
        if (HasExit(_exits, RuinExits.Ahead))
            growth.ExtendRuins(this, Rotation.None, 2, 1, 9);
        if (HasExit(_exits, RuinExits.Left))
            growth.ExtendRuins(this, Rotation.Counterclockwise90, 5, 1, 2);
        if (HasExit(_exits, RuinExits.Right))
            growth.ExtendRuins(this, Rotation.Clockwise90, -1, 1, 2);
    }

    internal override void Build(PieceCanvas canvas)
    {
        bool isLong = HasExit(_exits, RuinExits.Ahead);
        StrongholdWalls.BuildRuins(canvas, 4, 4, isLong ? 8 : 4);
        StrongholdWalls.OpenRuinDoor(canvas, 2, 1, 0, false);
        if (isLong)
            StrongholdWalls.OpenRuinDoor(canvas, 2, 1, 8, false);
        if (HasExit(_exits, RuinExits.Left))
            StrongholdWalls.OpenRuinDoor(canvas, 4, 1, 2, true);
        if (HasExit(_exits, RuinExits.Right))
            StrongholdWalls.OpenRuinDoor(canvas, 0, 1, 2, true);
    }

    private static bool HasExit(RuinExits exits, RuinExits exit) => (exits & exit) != 0;
}

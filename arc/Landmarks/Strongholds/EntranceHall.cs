using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class EntranceHall : StrongholdPiece
{
    internal EntranceHall(BlockPos corner) : base(0, Frame(corner, Direction.South, 0, 0, 18, 7, 18), Direction.South)
    {
    }

    internal override void Grow(StrongholdGrowth growth)
    {
        growth.StartWing(this, Rotation.None, 4, 1, 18);
        growth.StartWing(this, Rotation.Clockwise90, -1, 1, 13);
        growth.StartWing(this, Rotation.Clockwise180, 13, 1, -1);
        growth.StartWing(this, Rotation.Counterclockwise90, 18, 1, 4);
        growth.Add(new RuinedHut(new BlockPos(Box.X0 + 4, Box.Y0 + 8, Box.Z0 + 4)));
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 17, 6, 17);
        StrongholdDecor.BuildCornerStatue(canvas, 5, 1, 5, Direction.East, Direction.South);
        StrongholdDecor.BuildCornerStatue(canvas, 5, 1, 12, Direction.East, Direction.North);
        StrongholdDecor.BuildCornerStatue(canvas, 12, 1, 5, Direction.West, Direction.South);
        StrongholdDecor.BuildCornerStatue(canvas, 12, 1, 12, Direction.West, Direction.North);
        StrongholdDecor.BuildWallStatue(canvas, 9, 1, 16, Direction.North);
        StrongholdDecor.BuildWallStatue(canvas, 1, 1, 9, Direction.East);
        StrongholdDecor.BuildWallStatue(canvas, 8, 1, 1, Direction.South);
        StrongholdDecor.BuildWallStatue(canvas, 16, 1, 8, Direction.West);
        BuildDoors(canvas);
    }
}

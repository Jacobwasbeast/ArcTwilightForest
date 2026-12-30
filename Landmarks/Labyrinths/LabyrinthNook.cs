using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class LabyrinthNook : LandmarkPiece
{
    private const int Size = 5;

    private readonly Nook _nook;

    internal LabyrinthNook(BlockPos corner, Direction facing, Nook nook)
        : base(new BoundingBox(corner.X, corner.Y, corner.Z, corner.X + Size, corner.Y + Size, corner.Z + Size),
            facing) => _nook = nook;

    internal override int SpawnList => _nook.SpawnList;

    internal override void Build(PieceCanvas canvas) => _nook.Decorate(canvas);
}

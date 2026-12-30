using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal abstract class CastlePiece : TowerPiece
{
    private const int Overhang = 2;

    protected CastlePiece(int depth, BoundingBox box, Direction facing) : base(depth, box, facing)
    {
    }

    internal BlockPos Locate(int x, int y, int z) => PieceCanvas.Locate(Box, Facing, x, y, z);

    internal static BlockPos Step(BlockPos pos, Direction facing, int blocks) =>
        pos.Relative(facing.GetCounterClockWise(), blocks);

    protected static BoundingBox Stretch(BlockPos pos, Direction facing, int x, int y, int z, int lastX, int lastY,
        int lastZ)
    {
        var frame = new BoundingBox(pos.X, pos.Y, pos.Z, pos.X, pos.Y, pos.Z);
        BlockPos low = PieceCanvas.Locate(frame, facing, x, y, z);
        BlockPos high = PieceCanvas.Locate(frame, facing, lastX, lastY, lastZ);
        return BoundingBox.CreateProper(low.X, low.Y, low.Z, high.X, high.Y, high.Z);
    }

    protected static BoundingBox Center(BlockPos pos, int radius, int height) => new(pos.X - radius, pos.Y,
        pos.Z - radius, pos.X + radius, pos.Y + height, pos.Z + radius);

    protected static BoundingBox Crown(BoundingBox tower, int height) => Skirt(tower, tower.Y1 - 1, height + 1);

    protected static BoundingBox Skirt(BoundingBox tower, int y, int height, int overhang = Overhang) => new(
        tower.X0 - overhang, y, tower.Z0 - overhang, tower.X1 + overhang, y + height - 1, tower.Z1 + overhang);
}

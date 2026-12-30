using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal abstract class TowerPiece : LandmarkPiece
{
    private const long ColumnSalt = 321534781L;
    private const long RowSalt = 756839L;

    protected TowerPiece(int depth, BoundingBox box, Direction facing) : base(box, facing) => Depth = depth;

    internal int Depth { get; }

    protected static BoundingBox Frame(BlockPos corner, Direction facing, int size, int height)
    {
        int reach = size - 1;
        int top = corner.Y + height - 1;
        int x0 = facing == Direction.West || facing == Direction.North ? corner.X - reach : corner.X;
        int z0 = facing == Direction.East || facing == Direction.North ? corner.Z - reach : corner.Z;
        return new BoundingBox(x0, corner.Y, z0, x0 + reach, top, z0 + reach);
    }

    protected Random MakeRandom(Level level) =>
        new(level.GetSeed() + Box.X0 * ColumnSalt ^ Box.Z0 * RowSalt);

    protected BlockPos FindCornerBehind(BlockPos door, int size, Direction facing) =>
        PieceCanvas.Locate(Box, Facing, door.X, door.Y, door.Z).Relative(facing.GetCounterClockWise())
            .Relative(facing, -(size / 2)).Below();
}

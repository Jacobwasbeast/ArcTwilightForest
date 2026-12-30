using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class LabyrinthShaft : LandmarkPiece
{
    private const int Size = 5;
    private const int Depth = 9;
    private const int Rise = 11;

    internal LabyrinthShaft(BlockPos corner, Random random) : base(
        new BoundingBox(corner.X, TerrainHeights.SeaLevel - Depth, corner.Z, corner.X + Size,
            TerrainHeights.SeaLevel + Rise, corner.Z + Size), Direction.From2DDataValue(random.NextInt(4)))
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Shell(LabyrinthBlocks.Brick, GameBlocks.Air.DefaultBlockState, 0, 0, 0, Size, Depth + 1, Size, true);
        canvas.Clear(1, 0, 1, Size - 1, Depth + Rise, Size - 1);
    }
}

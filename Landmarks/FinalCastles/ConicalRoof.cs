using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class ConicalRoof : CastlePiece
{
    private const int Rings = 4;

    private readonly int _slope;

    internal ConicalRoof(int depth, BoundingBox tower, Direction facing, Random random)
        : this(depth, tower, facing, 2 + random.NextInt(3) + random.NextInt(3))
    {
    }

    private ConicalRoof(int depth, BoundingBox tower, Direction facing, int slope)
        : base(depth, Crown(tower, slope * Rings), facing) => _slope = slope;

    internal override void Build(PieceCanvas canvas)
    {
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            RoofParts.BuildCorner(side, 2);
            RoofParts.BuildCornice(side);
            for (int i = 2; i < 9; ++i)
            {
                int low = (i - 2) * _slope + 2;
                int high = low + _slope - 1;
                if (i < 7)
                    side.Fill(CastleBlocks.Brick, i - 1, low, i - 1, i, high, i);
                else
                    side.Fill(CastleBlocks.RoofTile, 16 - i, low, i, 16 - i, high, i);
                side.Fill(CastleBlocks.RoofTile, i + 1, low, i, 15 - i, high, i);
            }

            side.Fill(CastleBlocks.RoofTile, 8, _slope * 6 + 2, 8, 8, _slope * 7 + 2, 8);
        }
    }
}

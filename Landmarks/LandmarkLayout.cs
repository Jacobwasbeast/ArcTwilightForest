using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Landmarks;

internal sealed class LandmarkLayout
{
    private readonly List<LandmarkPiece> _pieces = new();

    internal LandmarkLayout(BlockPos start, Random random, GroundLevels ground)
    {
        Start = start;
        Random = random;
        Ground = ground;
    }

    internal BlockPos Start { get; }
    internal Random Random { get; }
    internal GroundLevels Ground { get; }
    internal IReadOnlyList<LandmarkPiece> Pieces => _pieces;

    internal void Add(LandmarkPiece piece) => _pieces.Add(piece);

    internal void Clear() => _pieces.Clear();

    internal void Trim(int count) => _pieces.RemoveRange(count, _pieces.Count - count);

    internal LandmarkPiece FindCollision(BoundingBox box, LandmarkPiece except = null)
    {
        foreach (LandmarkPiece piece in _pieces)
        {
            if (piece != except && piece.Box.Intersects(box))
                return piece;
        }

        return null;
    }
}

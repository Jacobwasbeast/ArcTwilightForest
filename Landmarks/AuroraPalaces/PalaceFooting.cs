using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceFooting : TowerPiece
{
    internal PalaceFooting(PalaceTower tower, LandmarkLayout layout)
        : base(tower.Depth + 1, Measure(tower.Box, layout), tower.Facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
    }

    private static BoundingBox Measure(BoundingBox tower, LandmarkLayout layout)
    {
        int lowest = tower.Y0;
        foreach (LandmarkPiece piece in layout.Pieces)
            lowest = Math.Min(lowest, piece.Box.Y0);
        return new BoundingBox(tower.X0, lowest, tower.Z0, tower.X1, tower.Y0, tower.Z1);
    }
}

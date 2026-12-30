using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Camps;

internal sealed class CampPath : LandmarkPiece
{
    private const int Sinking = 2;

    private readonly TemplateSpot _spot;

    internal CampPath(TemplateSpot spot) : base(spot.Box, spot.Rotation.Rotate(Direction.South)) => _spot = spot;

    internal override void Build(PieceCanvas canvas)
    {
        foreach (TemplateBlock block in _spot.Blocks)
        {
            BlockPos pos = _spot.Find(block.Pos);
            if (!canvas.Clip.Intersects(pos.X, pos.Z, pos.X, pos.Z))
                continue;
            int ground = canvas.Level.GetHeightmapHeight(pos.X, pos.Z);
            canvas.Put(block.State, new BlockPos(pos.X, ground - Sinking + block.Pos.Y, pos.Z));
        }
    }
}

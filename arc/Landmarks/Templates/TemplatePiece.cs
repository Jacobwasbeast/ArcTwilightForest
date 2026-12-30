using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Templates;

internal abstract class TemplatePiece : LandmarkPiece
{
    private readonly TemplateSpot _spot;
    private readonly BlockChange[] _changes;

    protected TemplatePiece(TemplateSpot spot, BoundingBox box, params BlockChange[] changes)
        : base(box, spot.Rotation.Rotate(Direction.South))
    {
        _spot = spot;
        _changes = changes;
    }

    internal override void Build(PieceCanvas canvas)
    {
        _spot.Place(canvas, _changes);
        foreach (TemplateMarker marker in _spot.FindMarkers(canvas.Clip))
            Furnish(canvas, marker.Name, marker.Pos);
    }

    protected Direction Turn(Direction direction) => _spot.Rotation.Rotate(direction);

    protected virtual void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
    }
}

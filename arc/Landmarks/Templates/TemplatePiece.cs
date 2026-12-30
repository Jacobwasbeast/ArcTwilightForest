using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Templates;

internal abstract class TemplatePiece : LandmarkPiece
{
    private readonly TemplateLayer[] _layers;

    protected TemplatePiece(BoundingBox box, params TemplateLayer[] layers)
        : base(box, layers[0].Spot.Rotation.Rotate(Direction.South)) => _layers = layers;

    internal override void Build(PieceCanvas canvas)
    {
        foreach (TemplateLayer layer in _layers)
        {
            layer.Place(canvas);
            foreach (TemplateMarker marker in layer.Spot.FindMarkers(canvas.Clip))
                Furnish(canvas, marker.Name, marker.Pos);
        }
    }

    protected Rotation Rotation => _layers[0].Spot.Rotation;

    protected Direction Turn(Direction direction) => Rotation.Rotate(direction);

    protected virtual void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
    }
}

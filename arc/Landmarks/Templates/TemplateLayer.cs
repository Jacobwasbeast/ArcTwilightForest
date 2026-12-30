namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class TemplateLayer
{
    private readonly BlockChange[] _changes;

    internal TemplateLayer(TemplateSpot spot, params BlockChange[] changes)
    {
        Spot = spot;
        _changes = changes;
    }

    internal TemplateSpot Spot { get; }

    internal void Place(PieceCanvas canvas) => Spot.Place(canvas, _changes);
}

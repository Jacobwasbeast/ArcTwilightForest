using System.Collections.Generic;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Braziers;

internal sealed class BrazierModel : Model
{
    private const float Scale = 0.0625f;

    private readonly ModelPart[] _parts;

    internal BrazierModel()
    {
        Dictionary<string, ModelPart> parts = ShapeReader.Read("brazier", this);
        _parts = new ModelPart[parts.Count];
        parts.Values.CopyTo(_parts, 0);
    }

    internal void Draw()
    {
        foreach (ModelPart part in _parts)
            part.Render(Scale, true, false);
    }
}

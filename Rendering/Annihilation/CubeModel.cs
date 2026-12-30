using System.Collections.Generic;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Annihilation;

internal sealed class CubeModel : Model
{
    private readonly ModelPart[] _parts;

    internal CubeModel()
    {
        Dictionary<string, ModelPart> parts = ShapeReader.Read("cube_of_annihilation", this);
        _parts = new ModelPart[parts.Count];
        parts.Values.CopyTo(_parts, 0);
    }

    internal void Draw(float scale)
    {
        foreach (ModelPart part in _parts)
            part.Render(scale, true, false);
    }
}

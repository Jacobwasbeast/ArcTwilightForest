using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Critters;

internal sealed class CicadaModel : CritterModel
{
    private readonly ModelPart[] _parts;

    internal CicadaModel() : base("cicada-model", 64, 32)
    {
        _parts = new[]
        {
            AddPart(0, 21, -4.0f, 7.9f, -5.0f, 8, 1, 9), AddPart(0, 11, -2.0f, 6.0f, -4.0f, 4, 2, 6),
            AddPart(0, 0, -1.0f, 7.0f, -5.0f, 2, 1, 8), AddPart(20, 15, 1.0f, 5.0f, 2.0f, 2, 2, 2),
            AddPart(20, 15, -3.0f, 5.0f, 2.0f, 2, 2, 2), AddPart(20, 0, -4.0f, 5.0f, -7.0f, 8, 1, 8)
        };
    }

    internal void Draw(bool useDisplayList)
    {
        foreach (ModelPart part in _parts)
            part.Render(Scale, useDisplayList, false);
    }
}

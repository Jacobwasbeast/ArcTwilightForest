using System.Collections.Generic;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Paintings;

internal sealed class PaintingArt
{
    internal PaintingArt(string name, JsonValue json)
    {
        Name = name;
        Width = (int)PaintingArts.ReadNumber(json, "width");
        Height = (int)PaintingArts.ReadNumber(json, "height");
        List<JsonValue> layers = json.Members["layers"].Items;
        Layers = new PaintingLayer[layers.Count];
        for (int i = 0; i < Layers.Length; ++i)
            Layers[i] = new PaintingLayer(layers[i], Width, Height);
    }

    internal string Name { get; }
    internal int Width { get; }
    internal int Height { get; }
    internal PaintingLayer[] Layers { get; }
}

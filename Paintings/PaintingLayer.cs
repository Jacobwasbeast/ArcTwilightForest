using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Paintings;

internal sealed class PaintingLayer
{
    internal PaintingLayer(JsonValue json, int width, int height)
    {
        Name = json.Members["path"].Text;
        IsBright = json.Members["fullbright"].Text == "true";
        IsEvenlyLit = json.Members["local_lighting"].Text == "true";
        Width = width;
        Height = height;
        if (json.Members.TryGetValue("parallax", out JsonValue drift))
        {
            Width = (int)PaintingArts.ReadNumber(drift, "width");
            Height = (int)PaintingArts.ReadNumber(drift, "height");
            DriftSpeed = PaintingArts.ReadNumber(drift, "multiplier");
            DriftsWithTime = drift.Members["type"].Text == "linear_time";
        }

        if (json.Members.TryGetValue("opacity_modifier", out JsonValue fade))
            Fade = new PaintingFade(fade);
    }

    internal string Name { get; }
    internal bool IsBright { get; }
    internal bool IsEvenlyLit { get; }
    internal int Width { get; }
    internal int Height { get; }
    internal float DriftSpeed { get; }
    internal bool DriftsWithTime { get; }
    internal PaintingFade Fade { get; }
}

using ArcTwilightForest.Critters;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Critters;

internal sealed class MoonwormModel : CritterModel
{
    private const float Ground = 7.0f;

    private readonly ModelPart[] _segments;

    internal MoonwormModel() : base("moonworm", 32, 32)
    {
        _segments = new[]
        {
            AddSegment(0, 2, 2, -3.0f, 2.0f), AddSegment(4, 4, 2, -1.0f, 3.0f), AddSegment(8, 2, 4, 3.0f, 0.0f),
            AddSegment(14, 2, 2, 2.0f, -2.0f)
        };
    }

    internal void Draw(WormCrawl crawl, float partialTicks, bool useDisplayList)
    {
        for (int i = 0; i < _segments.Length; ++i)
        {
            _segments[i].Y = Ground + (crawl?.GetLift(i, partialTicks) ?? 0.0f);
            _segments[i].Render(Scale, useDisplayList, false);
        }
    }

    private ModelPart AddSegment(int v, int width, int depth, float x, float z)
    {
        ModelPart part = AddPart(0, v, -1.0f, -1.0f, -1.0f, width, 2, depth);
        part.SetPos(x, Ground, z);
        return part;
    }
}

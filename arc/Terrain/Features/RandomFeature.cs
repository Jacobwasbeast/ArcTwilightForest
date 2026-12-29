using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class RandomFeature : Feature
{
    private readonly Feature _usual;
    private readonly FeatureChoice[] _choices;

    internal RandomFeature(Feature usual, params FeatureChoice[] choices) : base(false)
    {
        _usual = usual;
        _choices = choices;
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        foreach (FeatureChoice choice in _choices)
        {
            if (random.NextFloat() < choice.Chance)
                return choice.Feature.Place(level, random, origin);
        }

        return _usual != null && _usual.Place(level, random, origin);
    }
}

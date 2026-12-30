using ArcTwilightForest.Jets;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Rendering;

internal static class JetTints
{
    private const double HalfClimate = 0.5;
    private const double FullClimate = 1.0;

    internal static void Register()
    {
        BlockTints.Register((view, pos) => (int)BiomeColors.GetAverageGrassColor(view, pos),
            () => (int)GrassColor.Get(HalfClimate, FullClimate), TwilightJets.Smoker, TwilightJets.FireJet);
    }
}

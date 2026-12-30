using Arc.Api.Dimension;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Levels.Dimensions;

namespace ArcTwilightForest.Terrain;

internal static class TwilightWorld
{
    internal const long ConstantTime = 13000;

    internal static DimensionType Forest { get; private set; }

    internal static void Register()
    {
        TwilightBiomes.Register();
        ForestGrowths.Register();
        Forest = ArcDimensions.Register(TwilightRegistry.Id("twilight_forest"),
            new DimensionType(() => new TwilightDimension())
            {
                EnteringText = "dimension.twilightforest.entering", LeavingText = "dimension.twilightforest.leaving"
            });
    }
}

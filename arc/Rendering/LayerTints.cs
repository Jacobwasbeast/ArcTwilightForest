using Arc.Api.Client.Rendering;
using ArcTwilightForest.HollowLogs;
using ConsolesForever.Blocks;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Rendering;

internal static class LayerTints
{
    private const int Opaque = 0xFFFFFF;
    private const double HalfClimate = 0.5;
    private const double FullClimate = 1.0;

    internal static void Register()
    {
        ColorProviderRegistry.Block.Register((state, view, pos, index) =>
        {
            if (index == 0)
                return Opaque;
            uint color = view == null || pos == null
                ? GrassColor.Get(HalfClimate, FullClimate)
                : BiomeColors.GetAverageGrassColor(view, pos.Value);
            return (int)color & Opaque;
        }, TwilightHollowLogs.Lying);
        RegisterFoliage(TwilightHollowLogs.Climbable);
    }

    private static void RegisterFoliage(params Block[] blocks)
    {
        ColorProviderRegistry.Block.Register((state, view, pos, index) =>
        {
            if (index != 1)
                return Opaque;
            uint color = view == null || pos == null
                ? FoliageColor.GetDefaultColor()
                : BiomeColors.GetAverageFoliageColor(view, pos.Value);
            return (int)color & Opaque;
        }, blocks);
    }
}

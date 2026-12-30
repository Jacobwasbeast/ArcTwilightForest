using ArcTwilightForest.Building;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Aurora;

internal static class AuroraTints
{
    private const int Octaves = 2;
    private const int Raise = 128;
    private const float Size = 128.0f;
    private const float LeastHue = 0.37f;
    private const float MostHue = 0.67f;
    private const float Frequency = 1.5f;
    private const float CarriedHue = 0.45f;
    private const float PaleSaturation = 0.5f;
    private const float PaleValue = 0.9f;

    internal static void Register()
    {
        BlockTints.Register((view, pos) => Hue.ToColor(HueAt(pos), 1.0f, 1.0f),
            () => Hue.ToColor(CarriedHue, 1.0f, 1.0f), TwilightMasonry.AuroraBlock);
        BlockTints.Register((view, pos) => Hue.ToColor(HueAt(pos), PaleSaturation, PaleValue),
            () => Hue.ToColor(CarriedHue, PaleSaturation, PaleValue), TwilightMasonry.AuroraPillar,
            TwilightMasonry.AuroraSlab, TwilightMasonry.AuroraSlab.Double, TwilightMasonry.AuroraGlass);
    }

    private static float HueAt(BlockPos pos)
    {
        return SimplexNoise.Ripple(Octaves, Size, pos.Above(Raise), LeastHue, MostHue, Frequency);
    }
}

using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Fields;

internal static class TwilightFields
{
    private const float Unbreakable = -1.0f;
    private const float Resistance = 3600000.8f;
    private const int Glow = 2;

    internal static Block Violet { get; private set; }
    internal static Block Pink { get; private set; }
    internal static Block Orange { get; private set; }
    internal static Block Green { get; private set; }
    internal static Block Blue { get; private set; }

    internal static void Register()
    {
        Violet = Add("violet", MaterialColor.ColorPurple);
        Pink = Add("pink", MaterialColor.ColorPink);
        Orange = Add("orange", MaterialColor.ColorOrange);
        Green = Add("green", MaterialColor.ColorGreen);
        Blue = Add("blue", MaterialColor.ColorBlue);
    }

    private static Block Add(string color, MaterialColor mapColor)
    {
        return BuildingBlocks.Add(color + "_force_field", new ForceFieldBlock(mapColor),
            ArcBlockSettings.Of(Material.Glass, mapColor).Strength(Unbreakable, Resistance).Luminance(Glow)
                .NonOpaque());
    }
}

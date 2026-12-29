using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Clouds;

internal static class TwilightClouds
{
    private const float Hardness = 0.8f;
    private const float WispyHardness = 0.3f;

    internal static CloudBlock Fluffy { get; private set; }
    internal static CloudBlock Wispy { get; private set; }
    internal static CloudBlock Rainy { get; private set; }
    internal static CloudBlock Snowy { get; private set; }

    internal static void Register()
    {
        CloudPuffs.Register();
        Wispy = BuildingBlocks.Add("wispy_cloud", new WispyCloudBlock(),
            ArcBlockSettings.Of(Material.Wool, MaterialColor.Snow).Strength(WispyHardness, 0.0f)
                .Sounds(SoundType.Cloth).NonOpaque());
        Fluffy = Add("fluffy_cloud", CloudWeather.Natural);
        Rainy = Add("rainy_cloud", CloudWeather.Rainy);
        Snowy = Add("snowy_cloud", CloudWeather.Snowy);
    }

    private static CloudBlock Add(string name, CloudWeather weather)
    {
        return BuildingBlocks.Add(name, new CloudBlock(Material.Wool, MaterialColor.Ice, weather),
            ArcBlockSettings.Of(Material.Wool, MaterialColor.Ice).Strength(Hardness, 0.0f).Sounds(SoundType.Cloth)
                .TicksRandomly());
    }
}

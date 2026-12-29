using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.MagicWood;

internal static class TwilightMagicWood
{
    private const float CoreStrength = 2.0f;

    internal static Block TimeCore { get; private set; }
    internal static Block TransformationCore { get; private set; }
    internal static Block MiningCore { get; private set; }
    internal static Block SortingCore { get; private set; }

    internal static void Register()
    {
        CoreSparks.Register();
        TimeCore = AddCore("time", new TimeCoreBlock(MaterialColor.Dirt, MaterialColor.Podzol));
        TransformationCore = AddCore("transformation",
            new TransformationCoreBlock(MaterialColor.Wood, MaterialColor.Podzol));
        MiningCore = AddCore("mining", new MiningCoreBlock(MaterialColor.Sand, MaterialColor.Quartz));
        SortingCore = AddCore("sorting", new SortingCoreBlock(MaterialColor.Podzol, MaterialColor.ColorBrown));
    }

    private static Block AddCore(string wood, LogCoreBlock core)
    {
        return BuildingBlocks.Add(wood + "_log_core", core,
            ArcBlockSettings.Of(Material.Wood).Strength(CoreStrength).Sounds(SoundType.Wood));
    }
}

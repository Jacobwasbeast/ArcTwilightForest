using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Woods;

internal static class TwilightWoods
{
    private const float RootHardness = 2.0f;
    private const float RootResistance = 3.0f;

    internal static WoodSet TwilightOak { get; } = new(new WoodSpecies("twilight_oak",
        MaterialColor.Wood, MaterialColor.Podzol, MaterialColor.Wood));

    internal static WoodSet Canopy { get; } = new(new WoodSpecies("canopy",
        MaterialColor.Podzol, MaterialColor.ColorBrown, MaterialColor.Podzol));

    internal static WoodSet Mangrove { get; } = new(new WoodSpecies("mangrove",
        MaterialColor.Dirt, MaterialColor.Podzol, MaterialColor.Dirt));

    internal static WoodSet Dark { get; } = new(new WoodSpecies("dark",
        MaterialColor.ColorBrown, MaterialColor.Stone, MaterialColor.ColorOrange));

    internal static WoodSet Time { get; } = new(new WoodSpecies("time",
        MaterialColor.Dirt, MaterialColor.Podzol, MaterialColor.Dirt));

    internal static WoodSet Transformation { get; } = new(new WoodSpecies("transformation",
        MaterialColor.Wood, MaterialColor.Podzol, MaterialColor.Wood));

    internal static WoodSet Mining { get; } = new(new WoodSpecies("mining",
        MaterialColor.Sand, MaterialColor.Quartz, MaterialColor.Sand));

    internal static WoodSet Sorting { get; } = new(new WoodSpecies("sorting",
        MaterialColor.Podzol, MaterialColor.ColorBrown, MaterialColor.Podzol));

    internal static void Register()
    {
        foreach (WoodSet set in new[]
                 {
                     TwilightOak, Canopy, Mangrove, Dark, Time, Transformation, Mining, Sorting
                 })
            set.Register();
        AddRoot("root", RootResistance);
        AddRoot("mangrove_root", RootHardness);
    }

    private static void AddRoot(string name, float resistance)
    {
        BuildingBlocks.Add(name, new RootBlock(), ArcBlockSettings.Of(Material.Wood)
            .Strength(RootHardness, resistance).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes));
    }
}

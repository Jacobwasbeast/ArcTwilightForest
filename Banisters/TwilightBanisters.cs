using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Banisters;

internal static class TwilightBanisters
{
    private const float Hardness = 2.0f;
    private const float Resistance = 3.0f;
    private const int FuelTicks = 300;
    private const int Ignition = 5;
    private const int Burning = 20;

    internal static void Register()
    {
        Add("oak", MaterialColor.Wood, true);
        Add("spruce", MaterialColor.Podzol, true);
        Add("birch", MaterialColor.Sand, true);
        Add("jungle", MaterialColor.Dirt, true);
        Add("acacia", MaterialColor.ColorOrange, true);
        Add("dark_oak", MaterialColor.ColorBrown, true);
        Add("crimson", MaterialColor.CrimsonStem, false);
        Add("warped", MaterialColor.WarpedStem, false);
        foreach (WoodSet set in TwilightWoods.All)
            Add(set.Species.Name, set.Species.Planks, true);
    }

    private static void Add(string wood, MaterialColor color, bool burns)
    {
        BanisterBlock block = BuildingBlocks.Add(wood + "_banister", new BanisterBlock(color),
            ArcBlockSettings.Of(Material.Wood, color).Strength(Hardness, Resistance).Sounds(SoundType.Wood)
                .NonOpaque().BreakByTool(ArcToolTags.Axes));
        FuelRegistry.Instance.Add(Item.ByBlock(block), FuelTicks);
        if (burns)
            FlammableBlockRegistry.GetDefaultInstance().Add(block, Ignition, Burning);
    }
}

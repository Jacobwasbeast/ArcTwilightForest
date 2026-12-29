using System.Collections.Generic;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.HollowLogs;

internal static class TwilightHollowLogs
{
    private const float Hardness = 2.0f;
    private const int Ignition = 5;
    private const int Burning = 5;
    private const int FuelTicks = 300;

    private static readonly List<Block> s_lying = new();
    private static readonly List<Block> s_climbable = new();
    private static readonly List<Block> s_all = new();

    internal static Block[] Lying => s_lying.ToArray();
    internal static Block[] Climbable => s_climbable.ToArray();
    internal static Block[] All => s_all.ToArray();

    internal static void Register()
    {
        Add("oak_log", MaterialColor.Podzol, MaterialColor.Wood, true);
        Add("spruce_log", MaterialColor.ColorBrown, MaterialColor.Podzol, true);
        Add("birch_log", MaterialColor.Quartz, MaterialColor.Sand, true);
        Add("jungle_log", MaterialColor.Podzol, MaterialColor.Dirt, true);
        Add("acacia_log", MaterialColor.Stone, MaterialColor.ColorOrange, true);
        Add("dark_oak_log", MaterialColor.ColorBrown, MaterialColor.ColorBrown, true);
        Add("crimson_stem", MaterialColor.CrimsonHyphae, MaterialColor.CrimsonHyphae, false);
        Add("warped_stem", MaterialColor.WarpedHyphae, MaterialColor.WarpedHyphae, false);
        foreach (WoodSet set in TwilightWoods.All)
            Add(set.Species.Name + "_log", set.Species.Bark, set.Species.Heart, true);
    }

    private static void Add(string wood, MaterialColor bark, MaterialColor heart, bool burns)
    {
        string name = "hollow_" + wood;
        var standing = new StandingHollowLogBlock(heart);
        var item = new BlockItem(standing);
        var lying = new LyingHollowLogBlock(bark, item);
        var climbable = new ClimbableHollowLogBlock(heart, item, standing);
        standing.Lying = lying;
        standing.Laddered = climbable;
        TwilightRegistry.AddBlock(name + "_vertical", standing, MakeSettings(heart));
        TwilightRegistry.AddBlock(name + "_horizontal", lying, MakeSettings(bark));
        TwilightRegistry.AddBlock(name + "_climbable", climbable, MakeSettings(heart));
        s_lying.Add(lying);
        s_climbable.Add(climbable);
        s_all.AddRange(new Block[] { standing, lying, climbable });
        TwilightRegistry.AddItem(name, item, TwilightShelves.Blocks);
        FuelRegistry.Instance.Add(item, FuelTicks);
        if (!burns)
            return;
        FlammableBlockRegistry flammable = FlammableBlockRegistry.GetDefaultInstance();
        flammable.Add(standing, Ignition, Burning);
        flammable.Add(lying, Ignition, Burning);
        flammable.Add(climbable, Ignition, Burning);
    }

    private static ArcBlockSettings MakeSettings(MaterialColor color)
    {
        return ArcBlockSettings.Of(Material.Wood, color).Strength(Hardness).Sounds(SoundType.Wood).NonOpaque()
            .BreakByTool(ArcToolTags.Axes);
    }
}

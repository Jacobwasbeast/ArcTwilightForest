using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ArcTwilightForest.Woods.Boats;
using ArcTwilightForest.Woods.Chests;
using ArcTwilightForest.Woods.Signs;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Woods;

internal static class TwilightWoods
{
    private const float RootHardness = 2.0f;
    private const float RootResistance = 3.0f;
    private const float RootCompost = 0.5f;
    private const float LiverootCompost = 0.65f;
    private const int RootIgnition = 5;
    private const int RootBurning = 20;

    internal static WoodSet TwilightOak { get; } = new(new WoodSpecies("twilight_oak",
        MaterialColor.Wood, MaterialColor.Podzol, MaterialColor.Wood)
    {
        WallSignName = "twilight_wall_sign",
        ChestArt = "twilight"
    });

    internal static WoodSet Canopy { get; } = new(new WoodSpecies("canopy",
        MaterialColor.Podzol, MaterialColor.ColorBrown, MaterialColor.Podzol));

    internal static WoodSet Mangrove { get; } = new(new WoodSpecies("mangrove",
        MaterialColor.Dirt, MaterialColor.Podzol, MaterialColor.Dirt));

    internal static WoodSet Dark { get; } = new(new WoodSpecies("dark",
        MaterialColor.ColorBrown, MaterialColor.Stone, MaterialColor.ColorOrange)
    {
        ChestArt = "darkwood"
    });

    internal static WoodSet Time { get; } = new(new WoodSpecies("time",
        MaterialColor.Dirt, MaterialColor.Podzol, MaterialColor.Dirt));

    internal static WoodSet Transformation { get; } = new(new WoodSpecies("transformation",
        MaterialColor.Wood, MaterialColor.Podzol, MaterialColor.Wood));

    internal static WoodSet Mining { get; } = new(new WoodSpecies("mining",
        MaterialColor.Sand, MaterialColor.Quartz, MaterialColor.Sand));

    internal static WoodSet Sorting { get; } = new(new WoodSpecies("sorting",
        MaterialColor.Podzol, MaterialColor.ColorBrown, MaterialColor.Podzol));

    internal static WoodSet[] All { get; } =
    {
        TwilightOak, Canopy, Mangrove, Dark, Time, Transformation, Mining, Sorting
    };

    internal static Block Root { get; private set; }
    internal static Block MangroveRoot { get; private set; }
    internal static Block Liveroot { get; private set; }

    internal static void Register()
    {
        foreach (WoodSet set in All)
        {
            set.Register();
            WoodSigns.Register(set);
            WoodChests.Register(set);
        }

        WoodBoats.Register();
        Root = AddRoot("root", new Block(Material.Wood), RootResistance);
        MangroveRoot = AddRoot("mangrove_root", new Block(Material.Wood), RootHardness);
        Liveroot = AddRoot("liveroot_block", new LiverootBlock(), RootResistance);
        CompostingChanceRegistry.Instance.Add(Root, RootCompost);
        CompostingChanceRegistry.Instance.Add(Liveroot, LiverootCompost);
    }

    internal static WoodSet Get(string name)
    {
        foreach (WoodSet set in All)
            if (set.Species.Name == name)
                return set;
        return TwilightOak;
    }

    private static Block AddRoot(string name, Block block, float resistance)
    {
        BuildingBlocks.Add(name, block, ArcBlockSettings.Of(Material.Wood).Strength(RootHardness, resistance)
            .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes));
        FlammableBlockRegistry.GetDefaultInstance().Add(block, RootIgnition, RootBurning);
        return block;
    }
}

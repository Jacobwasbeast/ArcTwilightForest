using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Thorns;

internal static class TwilightThorns
{
    private const float ThornHardness = 50.0f;
    private const float ThornResistance = 2000.0f;
    private const float RoseHardness = 10.0f;
    private const float RoseCompost = 0.5f;
    private static Block s_brownThorns;
    private static Block s_burntThorns;
    private static Block s_rose;

    internal static Block GreenThorns { get; private set; }
    internal static TwilightLeafBlock Leaves { get; private set; }

    internal static Block[] Cutouts { get; private set; }

    internal static void Register()
    {
        s_brownThorns = AddThorns("brown_thorns", MaterialColor.Podzol);
        GreenThorns = AddThorns("green_thorns", MaterialColor.Plant);
        s_burntThorns = BuildingBlocks.Add("burnt_thorns", new BurntThornsBlock(),
            ArcBlockSettings.Of(Material.Wood).BreakInstantly().Sounds(SoundType.Sand));
        s_rose = BuildingBlocks.Add("thorn_rose", new ThornRoseBlock(),
            ArcBlockSettings.Of(Material.Plant).Strength(RoseHardness, 0.0f).Sounds(SoundType.Grass));
        CompostingChanceRegistry.Instance.Add(s_rose, RoseCompost);
        Leaves = TwilightTrees.AddLeaves("thorn_leaves", new TwilightLeafBlock(HoldsLeaves));
        Cutouts = new[]
        {
            s_brownThorns, GreenThorns, s_burntThorns, s_rose, AddPot("potted_thorn", s_brownThorns),
            AddPot("potted_green_thorn", GreenThorns), AddPot("potted_dead_thorn", s_burntThorns)
        };
    }

    internal static bool HoldsLeaves(Block block) => block == s_brownThorns || block == GreenThorns;

    internal static bool JoinsThorns(Block block)
    {
        return block is ThornsBlock || block == s_rose || block == Leaves || block == TwilightMasonry.WeatheredDeadrock;
    }

    private static Block AddThorns(string name, MaterialColor color)
    {
        return BuildingBlocks.Add(name, new ThornsBlock(color),
            ArcBlockSettings.Of(Material.Wood).Strength(ThornHardness, ThornResistance).Sounds(SoundType.Wood));
    }

    private static Block AddPot(string name, Block thorns)
    {
        return TwilightRegistry.AddBlock(name, new ThornPotBlock(thorns),
            ArcBlockSettings.Of(Material.Decoration).BreakInstantly());
    }
}

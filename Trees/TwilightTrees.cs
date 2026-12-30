using System.Collections.Generic;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Trees.Features;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Trees;

internal static class TwilightTrees
{
    private const float LeafHardness = 0.2f;
    private const float DarkHardness = 2.0f;
    private const float DarkResistance = 10.0f;
    private const float StalkLeafCompost = 0.5f;
    private const float CommonCompost = 0.3f;
    private const float RareCompost = 0.5f;
    private const int LeafIgnition = 30;
    private const int LeafBurning = 60;
    private const int DarkBurning = 1;

    internal static TwilightLeafBlock OakLeaves { get; private set; }
    internal static TwilightLeafBlock CanopyLeaves { get; private set; }
    internal static TwilightLeafBlock MangroveLeaves { get; private set; }
    internal static TwilightLeafBlock DarkLeaves { get; private set; }
    internal static TwilightLeafBlock HardenedDarkLeaves { get; private set; }
    internal static TwilightLeafBlock RainbowOakLeaves { get; private set; }
    internal static TwilightLeafBlock TimeLeaves { get; private set; }
    internal static TwilightLeafBlock TransformationLeaves { get; private set; }
    internal static TwilightLeafBlock MiningLeaves { get; private set; }
    internal static TwilightLeafBlock SortingLeaves { get; private set; }
    internal static TwilightLeafBlock BeanstalkLeaves { get; private set; }
    internal static List<Block> Saplings { get; } = new();

    internal static void Register()
    {
        RegisterLeaves();
        RegisterSaplings();
    }

    internal static TwilightLeafBlock AddLeaves(string name, TwilightLeafBlock block,
        float compost = CommonCompost)
    {
        BuildingBlocks.Add(name, block, MakeLeafSettings().Strength(LeafHardness));
        CompostingChanceRegistry.Instance.Add(block, compost);
        FlammableBlockRegistry.GetDefaultInstance().Add(block, LeafIgnition, LeafBurning);
        return block;
    }

    private static void RegisterLeaves()
    {
        OakLeaves = AddLeaves("twilight_oak_leaves", new TwilightLeafBlock());
        CanopyLeaves = AddLeaves("canopy_leaves", new TwilightLeafBlock());
        MangroveLeaves = AddLeaves("mangrove_leaves", new TwilightLeafBlock());
        DarkLeaves = new DarkLeafBlock();
        BuildingBlocks.Add("dark_leaves", DarkLeaves, MakeLeafSettings().Strength(DarkHardness, DarkResistance));
        CompostingChanceRegistry.Instance.Add(DarkLeaves, CommonCompost);
        HardenedDarkLeaves = TwilightRegistry.AddBlock("hardened_dark_leaves", new DarkLeafBlock(DarkLeaves),
            MakeLeafSettings().Strength(DarkHardness, DarkResistance));
        FlammableBlockRegistry fire = FlammableBlockRegistry.GetDefaultInstance();
        fire.Add(DarkLeaves, 0, DarkBurning);
        fire.Add(HardenedDarkLeaves, 0, DarkBurning);
        RainbowOakLeaves = AddLeaves("rainbow_oak_leaves", new TwilightLeafBlock());
        TimeLeaves = AddLeaves("time_leaves", new TwilightLeafBlock());
        TransformationLeafBlock.RegisterRune();
        TransformationLeaves = AddLeaves("transformation_leaves", new TransformationLeafBlock());
        MiningLeaves = AddLeaves("mining_leaves", new TwilightLeafBlock());
        SortingLeaves = AddLeaves("sorting_leaves", new TwilightLeafBlock());
        BeanstalkLeaves = AddLeaves("beanstalk_leaves",
            new TwilightLeafBlock(block => block == TwilightMasonry.HugeStalk), StalkLeafCompost);
    }

    private static void RegisterSaplings()
    {
        TreePalette oak = TreePalette.Of(TwilightWoods.TwilightOak, OakLeaves);
        TreePalette rainbow = TreePalette.Of(TwilightWoods.TwilightOak, RainbowOakLeaves);
        TreePalette canopy = TreePalette.Of(TwilightWoods.Canopy, CanopyLeaves);
        AddSapling("twilight_oak", CommonCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new OakFeature(oak, new TreeClearance(1, 0, 1), true),
            RareSingle = new LargeOakFeature(oak, true),
            Mega = new MegaOakFeature(oak, TreeRecipes.ForestOakHeight, true),
            RareMega = new MegaOakFeature(oak, TreeRecipes.SavannaOakHeight, true)
        }));
        AddSapling("canopy", CommonCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = TreeRecipes.MakeCanopy(canopy, true),
            Mega = new MegaCanopyFeature(canopy, true)
        }));
        AddSapling("mangrove", CommonCompost, new MangroveSaplingBlock(new SaplingGrowth
        {
            Single = TreeRecipes.MakeMangrove(TreePalette.Of(TwilightWoods.Mangrove, MangroveLeaves), true)
        }));
        AddSapling("darkwood", CommonCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = TreeRecipes.MakeDark(TreePalette.Of(TwilightWoods.Dark, DarkLeaves), true)
        }));
        AddSapling("hollow_oak", RareCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new HollowOakFeature(oak, true)
        }));
        AddSapling("rainbow_oak", CommonCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new OakFeature(rainbow, new TreeClearance(1, 1, 1), true),
            RareSingle = new LargeOakFeature(rainbow, true)
        }));
        AddSapling("time", RareCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new TimeTreeFeature(TreePalette.Of(TwilightWoods.Time, TimeLeaves), true)
        }));
        AddSapling("transformation", RareCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = TreeRecipes.MakeTransformation(
                TreePalette.Of(TwilightWoods.Transformation, TransformationLeaves), true)
        }));
        AddSapling("mining", RareCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new MiningTreeFeature(TreePalette.Of(TwilightWoods.Mining, MiningLeaves), true)
        }));
        AddSapling("sorting", RareCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new SortingTreeFeature(TreePalette.Of(TwilightWoods.Sorting, SortingLeaves), true)
        }));
    }

    private static void AddSapling(string wood, float compost, TwilightSaplingBlock sapling)
    {
        string name = wood + "_sapling";
        BuildingBlocks.Add(name, sapling, ArcBlockSettings.Of(Material.Plant).BreakInstantly().TicksRandomly()
            .Sounds(SoundType.Grass));
        CompostingChanceRegistry.Instance.Add(sapling, compost);
        Block potted = TwilightRegistry.AddBlock("potted_" + name, new PottedPlantBlock(sapling),
            ArcBlockSettings.Of(Material.Decoration).BreakInstantly());
        Saplings.Add(sapling);
        Saplings.Add(potted);
    }

    private static ArcBlockSettings MakeLeafSettings()
    {
        return ArcBlockSettings.Of(Material.Leaves).Sounds(SoundType.Grass).TicksRandomly();
    }
}

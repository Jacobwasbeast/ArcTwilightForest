using System.Collections.Generic;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Trees.Features;
using ArcTwilightForest.Trees.Shapes;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Trees;

internal static class TwilightTrees
{
    private const float LeafHardness = 0.2f;
    private const float DarkHardness = 2.0f;
    private const float DarkResistance = 10.0f;
    private const float CommonCompost = 0.3f;
    private const float RareCompost = 0.5f;
    private const int LeafIgnition = 30;
    private const int LeafBurning = 60;
    private const int DarkBurning = 1;
    private const int ForestOakHeight = 24;
    private const int SavannaOakHeight = 16;
    private const int MangrovePlainRoots = 4;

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

    internal static TwilightLeafBlock AddLeaves(string name, TwilightLeafBlock block)
    {
        BuildingBlocks.Add(name, block, MakeLeafSettings().Strength(LeafHardness));
        CompostingChanceRegistry.Instance.Add(block, CommonCompost);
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
        TransformationLeaves = AddLeaves("transformation_leaves", new TwilightLeafBlock());
        MiningLeaves = AddLeaves("mining_leaves", new TwilightLeafBlock());
        SortingLeaves = AddLeaves("sorting_leaves", new TwilightLeafBlock());
        BeanstalkLeaves = AddLeaves("beanstalk_leaves",
            new TwilightLeafBlock(block => block == TwilightMasonry.HugeStalk));
    }

    private static void RegisterSaplings()
    {
        TreePalette oak = MakePalette(TwilightWoods.TwilightOak, OakLeaves);
        TreePalette rainbow = MakePalette(TwilightWoods.TwilightOak, RainbowOakLeaves);
        TreePalette canopy = MakePalette(TwilightWoods.Canopy, CanopyLeaves);
        AddSapling("twilight_oak", CommonCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new OakFeature(oak, new TreeClearance(1, 0, 1), true),
            RareSingle = new LargeOakFeature(oak, true),
            Mega = new MegaOakFeature(oak, ForestOakHeight, true),
            RareMega = new MegaOakFeature(oak, SavannaOakHeight, true)
        }));
        AddSapling("canopy", CommonCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = MakeCanopyTree(canopy, true),
            Mega = new MegaCanopyFeature(canopy, true)
        }));
        AddSapling("mangrove", CommonCompost, new MangroveSaplingBlock(new SaplingGrowth
        {
            Single = MakeMangroveTree(MakePalette(TwilightWoods.Mangrove, MangroveLeaves), true)
        }));
        AddSapling("darkwood", CommonCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = MakeDarkTree(MakePalette(TwilightWoods.Dark, DarkLeaves), true)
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
            Single = new TimeTreeFeature(MakePalette(TwilightWoods.Time, TimeLeaves), true)
        }));
        AddSapling("mining", RareCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new MiningTreeFeature(MakePalette(TwilightWoods.Mining, MiningLeaves), true)
        }));
        AddSapling("sorting", RareCompost, new TwilightSaplingBlock(new SaplingGrowth
        {
            Single = new SortingTreeFeature(MakePalette(TwilightWoods.Sorting, SortingLeaves), true)
        }));
    }

    private static BranchingTreeFeature MakeCanopyTree(TreePalette palette, bool notifies)
    {
        return new BranchingTreeFeature(palette, notifies)
        {
            Trunk = new BranchingTrunk
            {
                BaseHeight = 20, ExtraHeight = 5, MoreHeight = 5, BranchDrop = 12, Branches = 3, ExtraBranches = 1,
                BranchLength = 10.0, BranchTurn = 0.3, BranchTilt = 0.2, CoversBase = true
            },
            Foliage = new SpheroidFoliage
            {
                Width = System.MathF.Sqrt(17.0f), Height = 1.5f, Bias = -0.2f, Tufts = 24
            },
            Roots = TreeRoots.Living,
            Clearance = new TreeClearance(20, 0, 5),
            Fireflies = 2
        };
    }

    private static BranchingTreeFeature MakeMangroveTree(TreePalette palette, bool notifies)
    {
        return new BranchingTreeFeature(palette, notifies)
        {
            Trunk = new BranchingTrunk
            {
                BaseHeight = 7, ExtraHeight = 4, Rise = 4, BranchDrop = 6, ExtraBranches = 3,
                BranchLength = 6.0, BranchTurn = 0.3, BranchTilt = 0.25
            },
            Foliage = new SpheroidFoliage { Width = 2.5f, Height = 1.5f, ExtraWidth = 2, Bias = -0.25f, Tufts = 15 },
            Roots = new TreeRoots
            {
                Strands = 3, ExtraStrands = 1, Length = 12, PlainWeight = MangrovePlainRoots,
                Exposed = TwilightWoods.MangroveRoot
            },
            Clearance = new TreeClearance(4, 1, 1),
            VineChance = 0.125f
        };
    }

    private static DarkTreeFeature MakeDarkTree(TreePalette palette, bool notifies)
    {
        return new DarkTreeFeature(palette, notifies)
        {
            Trunk = new BranchingTrunk
            {
                BaseHeight = 9, ExtraHeight = 1, MoreHeight = 1, BranchDrop = 6, Branches = 4,
                BranchLength = 8.0, BranchTurn = 0.23, BranchTilt = 0.23
            },
            Foliage = new SpheroidFoliage { Width = 4.5f, Height = 2.25f, ExtraWidth = 1, Bias = 0.45f, Tufts = 36 },
            Roots = TreeRoots.Living,
            Clearance = new TreeClearance(4, 1, 1)
        };
    }

    private static TreePalette MakePalette(WoodSet woods, Block leaves)
    {
        return TreePalette.Of(woods.Log, woods.Wood, leaves);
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

using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Materials;

internal static class TwilightMaterials
{
    private const float MetalHardness = 5.0f;
    private const float MetalResistance = 6.0f;
    private const float CarminiteHardness = 1.5f;
    private const float CarminiteResistance = 10.0f;
    private const float KnightmetalResistance = 40.0f;
    private const float FurHardness = 0.8f;
    private const int FurIgnition = 20;
    private const int FurBurning = 20;
    private const float LiverootCompost = 0.5f;

    internal static Item NagaScale { get; private set; }
    internal static Item Liveroot { get; private set; }
    internal static Item BorerEssence { get; private set; }
    internal static Item IronwoodIngot { get; private set; }
    internal static Item SteeleafIngot { get; private set; }
    internal static Item KnightmetalIngot { get; private set; }
    internal static Item FieryIngot { get; private set; }
    internal static Item ArcticFur { get; private set; }
    internal static Item AlphaYetiFur { get; private set; }
    internal static Block ArcticFurBlock { get; private set; }

    internal static void Register()
    {
        NagaScale = AddItem("naga_scale", new UncommonItem());
        AddItem("raven_feather", new Item());
        Liveroot = AddItem("liveroot", new Item());
        CompostingChanceRegistry.Instance.Add(Liveroot, LiverootCompost);
        AddPlain("magic_map_focus", "maze_map_focus", "raw_ironwood");
        IronwoodIngot = AddItem("ironwood_ingot", new Item());
        SteeleafIngot = AddItem("steeleaf_ingot", new Item());
        AddPlain("maze_slime_ball", "wrought_iron_bar", "armor_shard", "armor_shard_cluster");
        KnightmetalIngot = AddItem("knightmetal_ingot", new Item());
        AddPlain("knightmetal_ring");
        AddItem("tannin", new ArcItemSettings().RecipeRemainder(Items.GlassBottle).Build());
        AddPlain("treated_leather", "tanned_leather");
        BorerEssence = AddItem("borer_essence", new Item());
        AddItem("crown_splinter", new UncommonItem());
        AddPlain("carminite", "four_leaf_clover");
        ArcticFur = AddItem("arctic_fur", new Item());
        AlphaYetiFur = AddItem("alpha_yeti_fur", new UncommonItem());
        AddItem("fiery_blood", new UncommonItem());
        AddItem("fiery_tears", new UncommonItem());
        FieryIngot = AddItem("fiery_ingot", new ArcItemSettings().Fireproof().Apply(new UncommonItem()));
        BuildingBlocks.AddCube("ironwood_block", ArcBlockSettings.Of(Material.Wood)
            .Strength(MetalHardness, MetalResistance).Sounds(SoundType.Wood)
            .BreakByTool(ArcToolTags.Axes).BreakByTool(ArcToolTags.Pickaxes));
        BuildingBlocks.AddCube("steeleaf_block", ArcBlockSettings.Of(new Material(MaterialColor.Plant))
            .Strength(MetalHardness, MetalResistance).Sounds(SoundType.NetheriteBlock)
            .BreakByTool(ArcToolTags.Hoes));
        BuildingBlocks.AddCube("carminite_block", ArcBlockSettings.Of(Material.Metal, MaterialColor.ColorRed)
            .Strength(CarminiteHardness, CarminiteResistance).Sounds(SoundType.Metal)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
        AddStorage();
    }

    private static void AddStorage()
    {
        var fiery = new FieryBlock();
        BuildingBlocks.Add("fiery_block", fiery, new ArcItemSettings().Fireproof().Apply(new UncommonBlockItem(fiery)),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.TerracottaBlack).Strength(MetalHardness, MetalResistance)
                .Sounds(SoundType.Metal).NonOpaque().BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
        BuildingBlocks.Add("knightmetal_block", new KnightmetalBlock(), ArcBlockSettings.Of(Material.Metal)
            .Strength(MetalHardness, KnightmetalResistance).Sounds(SoundType.NetheriteBlock).NonOpaque()
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
        ArcticFurBlock = BuildingBlocks.Add("arctic_fur_block", new ArcticFurBlock(),
            ArcBlockSettings.Of(Material.Wool).Strength(FurHardness).Sounds(SoundType.Cloth));
        FlammableBlockRegistry.GetDefaultInstance().Add(ArcticFurBlock, FurIgnition, FurBurning);
    }

    private static void AddPlain(params string[] names)
    {
        foreach (string name in names)
            AddItem(name, new Item());
    }

    private static Item AddItem(string name, Item item) => TwilightRegistry.AddItem(name, item, TwilightShelves.Items);
}

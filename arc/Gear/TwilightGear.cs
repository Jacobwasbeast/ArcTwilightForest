using Arc.Api.Entity.Event;
using Arc.Api.Event.Player;
using Arc.Api.Loot;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ArcTwilightForest.Brewing;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

internal static class TwilightGear
{
    private const float IronwoodAxeSwing = -3.1f;
    private const float SteeleafAxeSwing = -3.0f;
    private const float IronwoodHoeSwing = -1.0f;
    private const float SteeleafHoeSwing = -0.5f;

    private static readonly (string Name, EquipmentSlot Slot)[] s_pieces =
    {
        ("helmet", EquipmentSlot.Head), ("chestplate", EquipmentSlot.Chest), ("leggings", EquipmentSlot.Legs),
        ("boots", EquipmentSlot.Feet)
    };

    internal static Item KnightmetalPickaxe { get; private set; }
    internal static Item KnightmetalShield { get; private set; }
    internal static Item GiantSword { get; private set; }
    internal static Item GiantPickaxe { get; private set; }
    internal static Item GoldMinotaurAxe { get; private set; }
    internal static Item DiamondMinotaurAxe { get; private set; }
    internal static Item IronwoodBoots { get; private set; }
    internal static Item IronwoodPickaxe { get; private set; }

    internal static void Register()
    {
        ArmourMetal.Prepare();
        EnchantedRecipe.Register();
        PotionRecipe.Register();
        AddIronwood();
        AddSteeleaf();
        AddKnightmetal();
        AddFiery();
        AddMaze();
        AddIce();
        AddGiant();
        AddPhantom();
        AddNaga();
        Registry.Register(Registry.Items, TwilightForestMod.Id + ":stale_bread", new StaleBreadItem());
        ServerLivingEntityEvents.AfterDamage.Register(WornSets.Answer);
        PlayerBlockBreakEvents.Before.Register(MazeWear.Apply);
        PlayerBlockBreakEvents.Before.Register(GiantDig.Start);
        LootTableEvents.ModifyBlockDrops.Register(FierySmelting.Apply);
        LootTableEvents.ModifyBlockDrops.Register(GiantDig.Merge);
    }

    private static void AddIronwood()
    {
        Add("ironwood_helmet", MakeArmour(ArmourMetal.Ironwood, EquipmentSlot.Head), ("aqua_affinity", 1));
        Add("ironwood_chestplate", MakeArmour(ArmourMetal.Ironwood, EquipmentSlot.Chest), ("protection", 1));
        Add("ironwood_leggings", MakeArmour(ArmourMetal.Ironwood, EquipmentSlot.Legs), ("protection", 1));
        IronwoodBoots = Add("ironwood_boots", MakeArmour(ArmourMetal.Ironwood, EquipmentSlot.Feet),
            ("feather_falling", 1));
        Add("ironwood_sword", new ForestSwordItem(GearMetal.Ironwood, GearTraits.Plain), ("knockback", 1));
        Add("ironwood_shovel", new ForestShovelItem(GearMetal.Ironwood, GearTraits.Plain), ("unbreaking", 1));
        IronwoodPickaxe = Add("ironwood_pickaxe", new ForestPickaxeItem(GearMetal.Ironwood, GearTraits.Plain),
            ("efficiency", 1));
        Add("ironwood_axe", new ForestAxeItem(GearMetal.Ironwood, GearTraits.Plain, IronwoodAxeSwing),
            ("fortune", 1));
        Add("ironwood_hoe", new ForestHoeItem(GearMetal.Ironwood, GearTraits.Plain, IronwoodHoeSwing),
            ("efficiency", 1));
    }

    private static void AddSteeleaf()
    {
        Add("steeleaf_helmet", MakeArmour(ArmourMetal.Steeleaf, EquipmentSlot.Head), ("projectile_protection", 2));
        Add("steeleaf_chestplate", MakeArmour(ArmourMetal.Steeleaf, EquipmentSlot.Chest), ("blast_protection", 2));
        Add("steeleaf_leggings", MakeArmour(ArmourMetal.Steeleaf, EquipmentSlot.Legs), ("fire_protection", 2));
        Add("steeleaf_boots", MakeArmour(ArmourMetal.Steeleaf, EquipmentSlot.Feet), ("feather_falling", 2));
        Add("steeleaf_sword", new ForestSwordItem(GearMetal.Steeleaf, GearTraits.Plain), ("looting", 2));
        Add("steeleaf_shovel", new ForestShovelItem(GearMetal.Steeleaf, GearTraits.Plain), ("efficiency", 2));
        Add("steeleaf_pickaxe", new ForestPickaxeItem(GearMetal.Steeleaf, GearTraits.Plain), ("fortune", 2));
        Add("steeleaf_axe", new ForestAxeItem(GearMetal.Steeleaf, GearTraits.Plain, SteeleafAxeSwing),
            ("efficiency", 2));
        Add("steeleaf_hoe", new ForestHoeItem(GearMetal.Steeleaf, GearTraits.Plain, SteeleafHoeSwing),
            ("fortune", 2));
    }

    private static void AddKnightmetal()
    {
        AddSet("knightmetal", ArmourMetal.Knightmetal, GearTraits.Plain);
        Add("knightmetal_sword", new KnightmetalSwordItem(new GearTraits(Rarity.Common, "knightmetal_sword")));
        KnightmetalPickaxe = Add("knightmetal_pickaxe",
            new KnightmetalPickaxeItem(new GearTraits(Rarity.Common, "knightmetal_pickaxe")));
        Add("knightmetal_axe", new KnightmetalAxeItem(new GearTraits(Rarity.Common, "knightmetal_axe")));
        KnightmetalShield = Add("knightmetal_shield", new KnightmetalShieldItem());
    }

    private static void AddFiery()
    {
        var traits = new GearTraits(Rarity.Uncommon, "fiery_armor");
        foreach ((string name, EquipmentSlot slot) in s_pieces)
            Add("fiery_" + name, Fireproof(new ForestArmourItem(ArmourMetal.Fiery, slot, traits)));
        Add("fiery_sword", Fireproof(new FierySwordItem(new GearTraits(Rarity.Uncommon, "fiery_sword"))));
        Add("fiery_pickaxe", Fireproof(new FieryPickaxeItem(new GearTraits(Rarity.Uncommon, "fiery_pickaxe"))));
    }

    private static void AddMaze()
    {
        Add("mazebreaker_pickaxe", new MazebreakerPickaxeItem(new GearTraits(Rarity.Rare)), ("efficiency", 4),
            ("unbreaking", 3), ("fortune", 2));
        GoldMinotaurAxe = Add("gold_minotaur_axe",
            new MinotaurAxeItem(ItemTier.Gold, new GearTraits(Rarity.Common, "minotaur_axe")));
        DiamondMinotaurAxe = Add("diamond_minotaur_axe",
            new MinotaurAxeItem(ItemTier.Diamond, new GearTraits(Rarity.Uncommon, "minotaur_axe")));
    }

    private static void AddIce()
    {
        var arctic = new GearTraits(Rarity.Common, "arctic_armor");
        foreach ((string name, EquipmentSlot slot) in s_pieces)
            Add("arctic_" + name, new ArcticArmourItem(slot, arctic));
        Add("ice_sword", new IceSwordItem());
        var yeti = new GearTraits(Rarity.Uncommon, "yeti_armor");
        Add("yeti_helmet", new ForestArmourItem(ArmourMetal.Yeti, EquipmentSlot.Head, yeti), ("protection", 2));
        Add("yeti_chestplate", new ForestArmourItem(ArmourMetal.Yeti, EquipmentSlot.Chest, yeti), ("protection", 2));
        Add("yeti_leggings", new ForestArmourItem(ArmourMetal.Yeti, EquipmentSlot.Legs, yeti), ("protection", 2));
        Add("yeti_boots", new ForestArmourItem(ArmourMetal.Yeti, EquipmentSlot.Feet, yeti), ("protection", 2),
            ("feather_falling", 4));
    }

    private static void AddGiant()
    {
        GiantSword = Add("giant_sword", new GiantSwordItem(GearTraits.Plain));
        GiantPickaxe = Add("giant_pickaxe",
            new GiantPickaxeItem(new GearTraits(Rarity.Common, "giant_pickaxe")));
        Item glass = Add("glass_sword", new GlassSwordItem());
        TwilightShelves.Equipment.Add(() => GlassSwordItem.MakeEndless(glass));
    }

    private static void AddPhantom()
    {
        var traits = new GearTraits(Rarity.Uncommon, "phantom_armor");
        Add("phantom_helmet", new ForestArmourItem(ArmourMetal.Phantom, EquipmentSlot.Head, traits));
        Add("phantom_chestplate", new ForestArmourItem(ArmourMetal.Phantom, EquipmentSlot.Chest, traits));
    }

    private static void AddNaga()
    {
        Add("naga_chestplate", MakeArmour(ArmourMetal.Naga, EquipmentSlot.Chest), ("fire_protection", 3));
        Add("naga_leggings", MakeArmour(ArmourMetal.Naga, EquipmentSlot.Legs), ("protection", 3));
    }

    private static void AddSet(string metal, ArmourMetal armour, GearTraits traits)
    {
        foreach ((string name, EquipmentSlot slot) in s_pieces)
            Add(metal + "_" + name, new ForestArmourItem(armour, slot, traits));
    }

    private static ForestArmourItem MakeArmour(ArmourMetal metal, EquipmentSlot slot) =>
        new(metal, slot, GearTraits.Plain);

    private static Item Fireproof(Item item) => new ArcItemSettings().Fireproof().Apply(item);

    private static Item Add(string name, Item item, params (string Name, int Level)[] enchantments)
    {
        TwilightRegistry.AddItem(name, item, TwilightShelves.Equipment);
        if (enchantments.Length > 0)
            GearEnchantments.Add(item, enchantments);
        return item;
    }
}

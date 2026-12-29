using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Recipes;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Ominous;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Scepters;

internal static class TwilightScepters
{
    private const float BoltWidth = 0.25f;
    private const int BoltRange = 150;
    private const int BoltUpdates = 5;
    private const int ZombieRange = 80;
    private const int EssenceStack = 16;

    internal static EntityType<TwilightBolt> BoltType { get; private set; }
    internal static EntityType<LoyalZombie> ZombieType { get; private set; }
    internal static ParticleType Dust { get; private set; }
    internal static ParticleType Orb { get; private set; }
    internal static ParticleType ShieldShard { get; private set; }
    internal static Item ExanimateEssence { get; private set; }
    internal static Item MysticCrown { get; private set; }
    internal static Item TwilightScepter { get; private set; }
    internal static Item LifeScepter { get; private set; }
    internal static Item ZombieScepter { get; private set; }
    internal static Item FortificationScepter { get; private set; }

    internal static void Register()
    {
        Dust = Registry.Register(Registry.ParticleTypes, TwilightForestMod.Id + ":magic_effect",
            ArcParticleTypes.WithData(1));
        Orb = TwilightRegistry.AddParticle("twilight_orb");
        ShieldShard = TwilightRegistry.AddParticle("shield_break");
        BoltType = TwilightProjectiles.Add<TwilightBolt>("wand_bolt", (type, level) => new TwilightBolt(level),
            BoltWidth, BoltRange, BoltUpdates);
        ZombieType = Registry.Register(Registry.EntityTypes, TwilightForestMod.Id + ":loyal_zombie",
            ArcEntityTypeBuilder.Create<LoyalZombie>(SpawnGroup.Monster, (type, level) => new LoyalZombie(level))
                .Dimensions(EntityDimensions.Changing(LoyalZombie.Width, LoyalZombie.Height))
                .TrackRangeBlocks(ZombieRange).ParentType(EntityType.TamableAnimal).Build());
        ExanimateEssence = TwilightRegistry.AddItem("exanimate_essence",
            new ExanimateEssenceItem().SetMaxStackSize(EssenceStack), TwilightShelves.Items);
        MysticCrown = Add("mystic_crown",
            new ArcItemSettings().EquipmentSlot(stack => EquipmentSlot.Head).Apply(new MysticCrownItem()));
        TwilightScepter = Add("twilight_scepter", new TwilightScepterItem());
        LifeScepter = Add("lifedrain_scepter", new LifeScepterItem());
        ZombieScepter = Add("zombie_scepter", new ZombieScepterItem());
        FortificationScepter = Add("fortification_scepter", new FortificationScepterItem());
        DispenserBlock.DispenserRegistry.Add(TwilightScepter, new TwilightScepterDispensing());
        CraftingRecipeTypeRegistry.Register(new Identifier(TwilightForestMod.Id, "scepter_repair"),
            ScepterRepairRecipe.Read);
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("essence_repair_recipe"),
            json => new RefillRecipe(item => item is ScepterItem, ExanimateEssence, int.MaxValue, 1));
        Fortification.Register();
    }

    private static Item Add(string name, Item item) =>
        TwilightRegistry.AddItem(name, item, TwilightShelves.Equipment);
}

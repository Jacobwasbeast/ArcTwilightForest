using Arc.Api.Enchanting;
using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Recipes;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcTwilightForest.Projectiles;

internal static class TwilightProjectiles
{
    internal const float SmallWidth = 0.25f;
    private const int ShortRange = 80;
    private const int LongRange = 150;
    private const int IceUpdates = 2;
    private const int WormUpdates = 3;
    private const int BoltUpdates = 5;
    private const int BlobUpdates = 3;
    private const int BlockUpdates = 2;
    private const int BerryUses = 64;

    internal static EntityType<IceBomb> IceBombType { get; private set; }
    internal static EntityType<IceSnowball> IceSnowballType { get; private set; }
    internal static EntityType<MoonwormShot> MoonwormType { get; private set; }
    internal static EntityType<NatureBolt> NatureBoltType { get; private set; }
    internal static EntityType<SlimeBlob> SlimeBlobType { get; private set; }
    internal static EntityType<SpikedBall> SpikedBallType { get; private set; }
    internal static EntityType<ThrownBlock> ThrownBlockType { get; private set; }
    internal static EntityType<TomeBolt> TomeBoltType { get; private set; }
    internal static Item MoonwormQueen { get; private set; }
    internal static Item BlockAndChain { get; private set; }

    internal static void Register()
    {
        IceBombType = Add<IceBomb>("thrown_ice", (type, level) => new IceBomb(level), IceBomb.Width, ShortRange,
            IceUpdates);
        MoonwormType = Add<MoonwormShot>("moonworm_shot", (type, level) => new MoonwormShot(level), SmallWidth,
            LongRange, WormUpdates);
        NatureBoltType = Add<NatureBolt>("nature_bolt", (type, level) => new NatureBolt(level), SmallWidth, LongRange,
            BoltUpdates);
        SpikedBallType = Add<SpikedBall>("chain_block", (type, level) => new SpikedBall(level), SpikedBall.Width,
            ShortRange, 1);
        SpikedBall.DefineData();
        SlimeBlobType = Add<SlimeBlob>("slime_blob", (type, level) => new SlimeBlob(level), SmallWidth, LongRange,
            BlobUpdates);
        IceSnowballType = Add<IceSnowball>("ice_snowball", (type, level) => new IceSnowball(level), SmallWidth,
            LongRange, BlobUpdates);
        TomeBoltType = Add<TomeBolt>("tome_bolt", (type, level) => new TomeBolt(level), SmallWidth, LongRange,
            BoltUpdates);
        ThrownBlockType = Add<ThrownBlock>("thrown_block", (type, level) => new ThrownBlock(level), ThrownBlock.Width,
            ShortRange, BlockUpdates);
        ThrownBlock.DefineData();
        BlockAndChain = AddItem("block_and_chain", new ChainBlockItem());
        Item iceBomb = AddItem("ice_bomb", new IceBombItem());
        MoonwormQueen = AddItem("moonworm_queen", new MoonwormQueenItem());
        DispenserBlock.DispenserRegistry.Add(iceBomb, new IceBombDispensing());
        DispenserBlock.DispenserRegistry.Add(MoonwormQueen, new MoonwormQueenDispensing());
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("moonworm_queen_repair_recipe"),
            json => new RefillRecipe(item => item == MoonwormQueen, TwilightPlants.Torchberries, BerryUses,
                int.MaxValue));
        EnchantmentEvents.AllowEnchanting.Register((enchantment, stack, context) =>
            stack.GetItem() is ChainBlockItem && IsForDigging(enchantment) ? TriState.True : TriState.Default);
    }

    internal static EntityType<T> Add<T>(string name, EntityType<T>.EntityFactory create, float width, int range,
        int updates, ulong parent = 0) where T : Entity
    {
        ArcEntityTypeBuilder<T> builder = ArcEntityTypeBuilder.Create(SpawnGroup.Misc, create)
            .Dimensions(EntityDimensions.Fixed(width, width)).TrackRangeBlocks(range).TrackedUpdateRate(updates)
            .ForceTrackedVelocityUpdates(true);
        if (parent != 0)
            builder.ParentType(parent);
        return Registry.Register(Registry.EntityTypes, TwilightForestMod.Id + ":" + name, builder.Build());
    }

    private static Item AddItem(string name, Item item) =>
        TwilightRegistry.AddItem(name, item, TwilightShelves.Equipment);

    private static bool IsForDigging(Enchantment enchantment)
    {
        return enchantment == Enchantments.Unbreaking || enchantment == Enchantments.Mending ||
               enchantment == Enchantments.BlockEfficiency || enchantment == Enchantments.SilkTouch ||
               enchantment == Enchantments.BlockFortune || enchantment == Enchantments.VanishingCurse;
    }
}

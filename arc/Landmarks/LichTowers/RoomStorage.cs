using ArcTwilightForest.Building;
using ArcTwilightForest.Jars;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Mobs.Monsters.Tome;
using ArcTwilightForest.Shelves;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Loot;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using GameItems = ConsolesForever.Items.Items;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class RoomStorage
{
    private const string MinecraftSpace = "minecraft:";
    private const int HauntedOdds = 12;
    private const int EmptySlotOdds = 3;
    private const int EnchantedOdds = 16;
    private const int HighestEnchanting = 40;
    private const int TurnsPerQuarter = 4;
    private const int Bottles = 3;
    private const int SplashOdds = 4;
    private const int PotionOdds = 7;
    private const uint FuelSlot = 4;
    private const int MostPowder = 5;
    private const int LeastFuel = 10;
    private const int FuelSpread = 11;

    internal static void PutChest(FurnitureSpot spot, string label)
    {
        spot.Canvas.PlaceChest(TowerLoot.Get(label), spot.Facing, spot.Pos);
        LowerShelf(spot);
    }

    internal static void PutJar(FurnitureSpot spot, string label, string turn)
    {
        spot.Put(TwilightJars.MasonJar.DefaultBlockState);
        Level level = spot.Canvas.Level;
        if (level.GetBlockEntity(spot.Pos) is MasonJarBlockEntity jar)
        {
            int quarters = QuarterTurns.Between(Direction.South, spot.Facing).Rotate(0, TurnsPerQuarter);
            jar.Fill(PickStored(level, label, spot.Random),
                quarters * TurnsPerQuarter + FurnitureRolls.RollTurn(turn, spot.Random));
        }

        LowerShelf(spot);
    }

    internal static void PutShelf(FurnitureSpot spot)
    {
        Random random = spot.Random;
        spot.PutTurned(TwilightShelving.Shelf.DefaultBlockState);
        Level level = spot.Canvas.Level;
        if (level.GetBlockEntity(spot.Pos) is not ChiseledShelfBlockEntity shelf)
            return;
        bool isHaunted = random.NextInt(HauntedOdds) == 0;
        for (uint slot = 0; slot < ChiseledShelfBlock.SlotCount; ++slot)
        {
            if (random.NextInt(EmptySlotOdds) == 0)
                continue;
            var book = new ItemInstance(GameItems.Book);
            if (!isHaunted && random.NextInt(EnchantedOdds) == 0)
                book = EnchantmentHelper.EnchantItem(random, book, 1 + random.NextInt(HighestEnchanting), false);
            shelf.SetItem(slot, book);
        }

        if (!isHaunted)
            return;
        ChiseledShelfBlock.StartHaunting(level, spot.Pos);
        shelf.Spawner.SetEntity(TomeMonsters.DeathTome.GameType);
        shelf.SetChanged();
    }

    internal static void PutBrewingStand(FurnitureSpot spot)
    {
        spot.Put(GameBlocks.BrewingStand.DefaultBlockState);
        if (spot.Canvas.Level.GetBlockEntity(spot.Pos) is not BrewingStandBlockEntity stand)
            return;
        Random random = spot.Random;
        Item bottle = random.NextInt(SplashOdds) == 0 ? GameItems.SplashPotion : GameItems.Potion;
        Potion potion = random.NextInt(PotionOdds) switch
        {
            0 => Potions.Water,
            < 4 => Potions.Healing,
            < 6 => Potions.Regeneration,
            _ => Potions.StrongHealing
        };
        for (uint slot = 0; slot < Bottles; ++slot)
            stand.SetItem(slot, PotionUtils.SetPotion(new ItemInstance(bottle), potion));
        stand.SetItem(FuelSlot, new ItemInstance(GameItems.BlazePowder, 1 + random.NextInt(MostPowder)));
        stand.Fuel = LeastFuel + random.NextInt(FuelSpread);
    }

    private static ItemInstance PickStored(Level level, string label, Random random)
    {
        if (label != TowerLoot.Jar)
            return new ItemInstance(JavaRecipes.ItemNamed(MinecraftSpace + label));
        var table = new ResourceLocation(TwilightForestMod.Id, TowerLoot.Get(label));
        LootTableContext context = new LootTableContextBuilder(level).Build();
        foreach (ItemInstance stack in level.LootTables.Get(table).GetRandomItems(random, context))
            return stack;
        return ItemInstance.Empty;
    }

    private static void LowerShelf(FurnitureSpot spot)
    {
        FurnitureSpot above = spot.Above;
        if (spot.Canvas.Level.GetBlockState(above.Pos).GetBlock() == TwilightMasonry.CanopyShelf)
            above.Put(TwilightRegistry.FindBlock("canopy_slab").DefaultBlockState
                .SetValue(HalfSlabBlock.Type, HalfSlabBlock.Top));
    }
}

using ArcTwilightForest.Gear;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Giants;

public sealed class ArmoredGiant : GiantMiner
{
    public ArmoredGiant(Level level) : base(level)
    {
    }

    internal override MobKind Kind => GiantMonsters.Armored;

    public override void PopulateDefaultEquipmentSlots(DifficultyInstance difficulty)
    {
        SetItemSlot(EquipmentSlot.Mainhand, new ItemInstance(TwilightGear.GiantSword));
        SetItemSlot(EquipmentSlot.Head, new ItemInstance(Items.IronHelmet));
        SetItemSlot(EquipmentSlot.Chest, new ItemInstance(Items.IronChestplate));
        SetItemSlot(EquipmentSlot.Legs, new ItemInstance(Items.IronLeggings));
        SetItemSlot(EquipmentSlot.Feet, new ItemInstance(Items.IronBoots));
    }
}

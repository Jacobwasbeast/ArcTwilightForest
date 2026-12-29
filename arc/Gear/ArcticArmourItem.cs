using ConsolesForever.Entities;

namespace ArcTwilightForest.Gear;

public sealed class ArcticArmourItem : ForestArmourItem
{
    internal const int UndyedColor = 0xBDCFD9;

    internal ArcticArmourItem(EquipmentSlot slot, GearTraits traits) : base(ArmourMetal.Arctic, slot, traits)
    {
    }

    public override bool IsDyeable() => true;
}

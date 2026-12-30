using System.Collections.Generic;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Gear;

public class ForestArmourItem : ArmorItem
{
    private readonly GearTraits _traits;

    internal ForestArmourItem(ArmourMetal metal, EquipmentSlot slot, GearTraits traits) : base(metal.Material, slot)
    {
        Metal = metal;
        _traits = traits;
    }

    internal ArmourMetal Metal { get; }

    public override Rarity GetRarity(ItemInstance itemInstance) => _traits.RarityOf(itemInstance);

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        repairItem.GetItem() == Metal.Repair;

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        _traits.Describe(lines);
    }
}

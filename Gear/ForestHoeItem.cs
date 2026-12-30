using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Gear;

public class ForestHoeItem : HoeItem
{
    private readonly GearMetal _metal;
    private readonly GearTraits _traits;

    internal ForestHoeItem(GearMetal metal, GearTraits traits, float attackSpeed) : base(metal.Tier)
    {
        _metal = metal;
        _traits = traits;
        AttackDamage = 0.0f;
        AttackSpeed = attackSpeed;
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => _traits.RarityOf(itemInstance);

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        _metal.Repairs(repairItem);

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        _traits.Describe(lines);
    }
}

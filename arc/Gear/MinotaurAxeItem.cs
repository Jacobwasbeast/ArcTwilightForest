using System.Collections.Generic;
using ArcTwilightForest.Combat;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Gear;

public sealed class MinotaurAxeItem : AxeItem, IStrikingItem
{
    private const float Damage = 6.0f;
    private const float Swing = -3.2f;
    private const float ChargeBonus = 7.0f;

    private readonly GearTraits _traits;

    internal MinotaurAxeItem(ItemTier tier, GearTraits traits) : base(tier)
    {
        _traits = traits;
        AttackDamage = Damage + tier.AttackDamageBonus;
        AttackSpeed = Swing;
    }

    public override int GetEnchantmentValue() => ItemTier.Gold.EnchantmentValue;

    public override Rarity GetRarity(ItemInstance itemInstance) => _traits.RarityOf(itemInstance);

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        _traits.Describe(lines);
    }

    float IStrikingItem.Strengthen(LivingEntity attacker, LivingEntity target, float damage)
    {
        if (!attacker.IsSprinting())
            return damage;
        MagicSparkles.Show(target);
        return damage + ChargeBonus;
    }
}

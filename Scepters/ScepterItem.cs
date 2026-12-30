using System.Collections.Generic;
using ArcTwilightForest.Enchanting;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Notices;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Scepters;

public abstract class ScepterItem : UncommonItem
{
    private const string UsesLeft = "item.twilightforest.scepter.desc";
    private const int RenewalTicks = 20;
    private const float CrownChance = 0.05f;

    protected ScepterItem(int uses)
    {
        SetMaxStackSize(1);
        SetMaxDamage(uses);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public sealed override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        return Wear.IsSpent(held) && !player.Abilities.Instabuild
            ? new InteractionResultHolder(InteractionResult.Fail, held)
            : new InteractionResultHolder(Cast(level, player, hand, held), held);
    }

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity entity, int slot, bool selected)
    {
        if (!level.IsClientSide && !selected && entity.TickCount % RenewalTicks == 0 && entity is Player player &&
            Wear.IsSpent(itemInstance) && RenewalEnchantment.IsOn(itemInstance))
            ScepterRenewal.Recharge(player, itemInstance);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        HoverLines.AddCount(lines, UsesLeft, Wear.GetLeft(itemInstance));
    }

    protected abstract InteractionResult Cast(Level level, Player player, InteractionHand hand, ItemInstance held);

    protected static void Spend(ItemInstance held, Player player)
    {
        if (!MysticCrownItem.IsWornBy(player) || player.Random.NextFloat() > CrownChance)
            Wear.Spend(held, 1, player);
    }
}

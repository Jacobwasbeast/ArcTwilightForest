using System.Collections.Generic;
using ArcTwilightForest.Materials;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Gear;

public sealed class KnightmetalShieldItem : ShieldItem
{
    private const int Uses = 1024;

    internal KnightmetalShieldItem() => SetMaxDamage(Uses);

    internal static bool TreatAsShield(ItemInstance stack, ref Item result)
    {
        if (stack.GetItem() is not KnightmetalShieldItem)
            return true;
        result = Items.Shield;
        return false;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
    }

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        repairItem.GetItem() == TwilightMaterials.KnightmetalIngot;
}

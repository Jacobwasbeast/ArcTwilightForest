using System.Collections.Generic;
using ArcTwilightForest.Notices;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Gear;

internal sealed class GearTraits
{
    private readonly Rarity _rarity;
    private readonly string _description;

    internal GearTraits(Rarity rarity, string description = null)
    {
        _rarity = rarity;
        _description = description == null ? null : "item." + TwilightForestMod.Id + "." + description + ".desc";
    }

    internal static GearTraits Plain { get; } = new(Rarity.Common);
    internal static GearTraits Uncommon { get; } = new(Rarity.Uncommon);

    internal Rarity RarityOf(ItemInstance stack)
    {
        if (stack == null || !stack.IsEnchanted())
            return _rarity;
        return _rarity == Rarity.Rare ? Rarity.Epic : Rarity.Rare;
    }

    internal void Describe(List<HtmlString> lines)
    {
        if (_description != null)
            HoverLines.AddGray(lines, _description);
    }
}

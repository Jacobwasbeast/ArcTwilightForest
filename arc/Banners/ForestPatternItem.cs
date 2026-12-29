using System.Collections.Generic;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Banners;

public sealed class ForestPatternItem : BannerPatternItem
{
    private readonly string _description;

    internal ForestPatternItem(BannerPattern pattern, string name) : base(pattern.Hashname, name,
        ForestRarity.Twilight) =>
        _description = "item." + TwilightForestMod.Id + "." + name + ".desc";

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced) =>
        HoverLines.AddGray(lines, _description);
}

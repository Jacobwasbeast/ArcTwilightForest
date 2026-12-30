using System.Collections.Generic;
using System.Globalization;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Jars;

public sealed class MasonJarItem : BlockItem
{
    internal MasonJarItem(MasonJarBlock block) : base(block)
    {
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        ItemInstance stored = JarContents.GetStored(itemInstance);
        if (!stored.IsEmpty())
            lines.Add(new HtmlString(
                stored.GetHoverName() + " x" + stored.GetCount().ToString(CultureInfo.InvariantCulture),
                MinecraftColour.Notset, false, false, 0));
    }
}

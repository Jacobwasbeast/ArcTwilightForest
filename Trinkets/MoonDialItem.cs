using System;
using System.Collections.Generic;
using System.Globalization;
using ArcTwilightForest.Materials;
using ArcTwilightForest.Notices;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Trinkets;

public sealed class MoonDialItem : UncommonItem
{
    private const string PhaseKey = "item.twilightforest.moon_dial.phase_";
    private const int April = 4;

    internal MoonDialItem()
    {
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        HoverLines.AddGray(lines, FindPhaseKey(player?.Level));
    }

    internal static string FindPhaseKey(Level level) => PhaseKey + Describe(level);

    private static string Describe(Level level)
    {
        if (level != null && level.Dimension.IsNaturalDimension())
            return level.GetMoonPhase().ToString(CultureInfo.InvariantCulture);
        return DateTime.Now is { Month: April, Day: 1 } ? "unknown_fools" : "unknown";
    }
}

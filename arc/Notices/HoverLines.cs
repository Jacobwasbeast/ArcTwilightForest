using System;
using System.Collections.Generic;
using System.Globalization;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Notices;

internal static class HoverLines
{
    private const string Blank = "%s";

    internal static void AddGray(List<HtmlString> lines, string key)
    {
        Add(lines, L10N.GetString(key));
    }

    internal static void AddCount(List<HtmlString> lines, string key, int count)
    {
        Add(lines, L10N.GetString(key).Replace(Blank, count.ToString(CultureInfo.InvariantCulture),
            StringComparison.Ordinal));
    }

    private static void Add(List<HtmlString> lines, string text)
    {
        lines.Add(new HtmlString(text, MinecraftColour.HTMLColor7, false, false, 0));
    }
}

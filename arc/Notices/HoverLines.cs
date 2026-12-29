using System.Collections.Generic;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Notices;

internal static class HoverLines
{
    internal static void AddGray(List<HtmlString> lines, string key)
    {
        lines.Add(new HtmlString(L10N.GetString(key), MinecraftColour.HTMLColor7, false, false, 0));
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Notices;

internal static class HoverLines
{
    private const string Blank = "%s";

    internal static void AddGray(List<HtmlString> lines, string key)
    {
        AddPlain(lines, L10N.GetString(key));
    }

    internal static void AddRed(List<HtmlString> lines, string key) =>
        lines.Add(new HtmlString(L10N.GetString(key), MinecraftColour.HTMLColorC, false, false, 0));

    internal static void AddCount(List<HtmlString> lines, string key, int count)
    {
        AddPlain(lines, Fill(key, count.ToString(CultureInfo.InvariantCulture)));
    }

    internal static string NameOf(Block block) => new ItemInstance(block).GetHoverName();

    internal static string Fill(string key, params string[] words)
    {
        string text = L10N.GetString(key);
        foreach (string word in words)
        {
            int blank = text.IndexOf(Blank, StringComparison.Ordinal);
            if (blank >= 0)
                text = text.Remove(blank, Blank.Length).Insert(blank, word);
        }

        return text;
    }

    internal static void AddPlain(List<HtmlString> lines, string text)
    {
        lines.Add(new HtmlString(text, MinecraftColour.HTMLColor7, false, false, 0));
    }
}

using System;
using ArcTwilightForest.Notices;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class GearKeys
{
    private const string KeyNote = " (keybind";

    internal static string Name(string textKey)
    {
        string text = HoverLines.Fill(textKey, L10N.GetString("travellers_gear.tap_left"),
            L10N.GetString("travellers_gear.tap_right"));
        int note = text.IndexOf(KeyNote, StringComparison.Ordinal);
        return note < 0 ? text : text[..note];
    }
}

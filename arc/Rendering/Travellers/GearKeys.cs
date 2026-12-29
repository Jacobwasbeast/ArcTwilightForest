using System;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class GearKeys
{
    private const string KeyNote = " (keybind";

    internal static string Name(string textKey)
    {
        string text = L10N.GetString(textKey);
        int note = text.IndexOf(KeyNote, StringComparison.Ordinal);
        return note < 0 ? text : text[..note];
    }
}

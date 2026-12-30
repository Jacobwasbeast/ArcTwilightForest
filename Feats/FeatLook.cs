using System;
using System.Collections.Generic;

namespace ArcTwilightForest.Feats;

internal sealed class FeatLook
{
    internal FeatLook(string icon) => Icon = icon;

    internal string Icon { get; }
    internal string Text { get; init; }
    internal int Experience { get; init; }
    internal bool IsHidden { get; init; }
    internal IReadOnlyList<string> Words { get; init; } = Array.Empty<string>();
}

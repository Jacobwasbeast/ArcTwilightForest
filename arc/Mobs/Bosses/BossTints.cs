using System.Collections.Generic;
using ConsolesForever.Entities.Mobs.Bosses;

namespace ArcTwilightForest.Mobs.Bosses;

internal static class BossTints
{
    private const int First = 100;

    private static readonly List<uint> s_tints = new();

    internal static BossBarColor Add(uint tint)
    {
        s_tints.Add(tint);
        return (BossBarColor)(First + s_tints.Count - 1);
    }

    internal static bool TryGet(int colour, out uint tint)
    {
        int index = colour - First;
        bool isFound = index >= 0 && index < s_tints.Count;
        tint = isFound ? s_tints[index] : 0;
        return isFound;
    }
}

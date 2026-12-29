using System.Collections.Generic;

namespace ArcTwilightForest.Prospecting;

internal static class OreScans
{
    private const int MostKept = 64;

    private static readonly Dictionary<int, OreScan> s_running = new();
    private static int s_lastId;

    internal static int Begin(OreScan scan)
    {
        if (s_running.Count >= MostKept)
            s_running.Clear();
        s_running[++s_lastId] = scan;
        return s_lastId;
    }

    internal static OreScan Find(int id) => s_running.GetValueOrDefault(id);

    internal static void End(int id) => s_running.Remove(id);
}

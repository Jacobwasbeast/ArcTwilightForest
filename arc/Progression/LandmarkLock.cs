using System.Collections.Generic;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Terrain;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Progression;

internal sealed class LandmarkLock
{
    private static readonly Dictionary<LandmarkStyle, LandmarkLock> s_byStyle = new();
    private static readonly Dictionary<Landmark, LandmarkLock> s_byKind = new();

    private readonly Feat _key;

    private LandmarkLock(Feat key, HintScout scout)
    {
        _key = key;
        Scout = scout;
    }

    internal HintScout Scout { get; }

    internal static void Register()
    {
        Add(Landmark.LichTower, ProgressFeats.Naga, "lichtower", 4);
        Add(Landmark.Labyrinth, ProgressFeats.Lich, "labyrinth", 5);
        Add(Landmark.HydraLair, ProgressFeats.Labyrinth, "hydralair", 4);
        Add(Landmark.KnightStronghold, ProgressFeats.Pedestal, "tfstronghold", 4);
        Add(Landmark.DarkTower, ProgressFeats.Knights, "darktower", 3);
        Add(Landmark.YetiLair, ProgressFeats.Lich, "yeticave", 3);
        Add(Landmark.AuroraPalace, ProgressFeats.Yeti, "icetower", 3);
        Add(Landmark.TrollCaves, ProgressFeats.Merge, "trollcave", 3);
        Add(Landmark.FinalCastle, ProgressFeats.Troll, "unknown", 2);
    }

    internal static LandmarkLock Get(Landmark kind) => s_byKind[kind];

    internal static bool TryGet(Landmark kind, out LandmarkLock found) => s_byKind.TryGetValue(kind, out found);

    internal static LandmarkLock Find(LandmarkPlan plan, Player player) =>
        s_byStyle.TryGetValue(plan.Style, out LandmarkLock found) && !found._key.IsDoneBy(player) ? found : null;

    private static void Add(Landmark kind, Feat key, string book, int pages)
    {
        var added = new LandmarkLock(key, new HintScout(book, pages));
        s_byKind.Add(kind, added);
        foreach (LandmarkStyle style in LandmarkStyles.Get(kind))
            s_byStyle.Add(style, added);
    }
}

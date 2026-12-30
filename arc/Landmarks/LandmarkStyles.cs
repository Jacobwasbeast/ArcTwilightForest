using System.Collections.Generic;
using ArcTwilightForest.Landmarks.AuroraPalaces;
using ArcTwilightForest.Landmarks.DarkTowers;
using ArcTwilightForest.Landmarks.HedgeMazes;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Landmarks.Labyrinths;
using ArcTwilightForest.Landmarks.Lairs;
using ArcTwilightForest.Landmarks.Strongholds;
using ArcTwilightForest.Terrain;

namespace ArcTwilightForest.Landmarks;

internal static class LandmarkStyles
{
    private static readonly Dictionary<Landmark, LandmarkStyle> s_styles = new();

    internal static void Register()
    {
        s_styles.Add(Landmark.SmallHollowHill, new HollowHillStyle(HillSizes.MakeSmall()));
        s_styles.Add(Landmark.MediumHollowHill, new HollowHillStyle(HillSizes.MakeMedium()));
        s_styles.Add(Landmark.LargeHollowHill, new HollowHillStyle(HillSizes.MakeLarge()));
        s_styles.Add(Landmark.HedgeMaze, new HedgeMazeStyle());
        s_styles.Add(Landmark.HydraLair, new HydraLairStyle());
        s_styles.Add(Landmark.Labyrinth, new LabyrinthStyle());
        s_styles.Add(Landmark.KnightStronghold, new StrongholdStyle());
        s_styles.Add(Landmark.DarkTower, new DarkTowerStyle());
        s_styles.Add(Landmark.YetiLair, new YetiLairStyle());
        s_styles.Add(Landmark.AuroraPalace, new AuroraPalaceStyle());
    }

    internal static LandmarkStyle Get(Landmark kind) => s_styles.GetValueOrDefault(kind);
}

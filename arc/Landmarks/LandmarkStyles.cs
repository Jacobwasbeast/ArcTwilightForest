using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.AuroraPalaces;
using ArcTwilightForest.Landmarks.Courtyards;
using ArcTwilightForest.Landmarks.DarkTowers;
using ArcTwilightForest.Landmarks.FinalCastles;
using ArcTwilightForest.Landmarks.GiantHouses;
using ArcTwilightForest.Landmarks.HedgeMazes;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Landmarks.Labyrinths;
using ArcTwilightForest.Landmarks.Lairs;
using ArcTwilightForest.Landmarks.LichTowers;
using ArcTwilightForest.Landmarks.QuestGroves;
using ArcTwilightForest.Landmarks.Scatter;
using ArcTwilightForest.Landmarks.Strongholds;
using ArcTwilightForest.Landmarks.TrollCaves;
using ArcTwilightForest.Terrain;

namespace ArcTwilightForest.Landmarks;

internal static class LandmarkStyles
{
    private static readonly Dictionary<Landmark, LandmarkStyle[]> s_styles = new();

    internal static void Register()
    {
        Add(Landmark.SmallHollowHill, new HollowHillStyle(HillSizes.MakeSmall()));
        Add(Landmark.MediumHollowHill, new HollowHillStyle(HillSizes.MakeMedium()));
        Add(Landmark.LargeHollowHill, new HollowHillStyle(HillSizes.MakeLarge()));
        Add(Landmark.HedgeMaze, new HedgeMazeStyle());
        Add(Landmark.NagaCourtyard, new CourtyardStyle());
        Add(Landmark.QuestGrove, new QuestGroveStyle());
        Add(Landmark.LichTower, new LichTowerStyle());
        Add(Landmark.HydraLair, new HydraLairStyle());
        Add(Landmark.Labyrinth, new LabyrinthStyle());
        Add(Landmark.KnightStronghold, new StrongholdStyle());
        Add(Landmark.DarkTower, new DarkTowerStyle());
        Add(Landmark.YetiLair, new YetiLairStyle());
        Add(Landmark.AuroraPalace, new AuroraPalaceStyle());
        Add(Landmark.TrollCaves, new TrollCaveStyle(), new GiantHouseStyle());
        Add(Landmark.FinalCastle, new FinalCastleStyle());
        ScatterRules.Register();
    }

    internal static LandmarkStyle[] Get(Landmark kind) =>
        s_styles.TryGetValue(kind, out LandmarkStyle[] styles) ? styles : Array.Empty<LandmarkStyle>();

    private static void Add(Landmark kind, params LandmarkStyle[] styles) => s_styles.Add(kind, styles);
}

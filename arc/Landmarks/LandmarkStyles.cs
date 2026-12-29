using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Hills;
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
    }

    internal static LandmarkStyle Get(Landmark kind) => s_styles.GetValueOrDefault(kind);
}

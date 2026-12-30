using System;

namespace ArcTwilightForest.Terrain;

internal static class LandmarkNames
{
    private const string TitlePrefix = "structure.twilightforest.";

    internal static string[] All { get; } =
    {
        "small_hollow_hill", "medium_hollow_hill", "large_hollow_hill", "hedge_maze", "quest_grove", "naga_courtyard",
        "lich_tower", "labyrinth", "hydra_lair", "knight_stronghold", "dark_tower", "yeti_cave", "aurora_palace",
        "troll_cave", "final_castle"
    };

    internal static string TitleOf(Landmark kind) =>
        TitlePrefix + All[(int)(kind == Landmark.QuestIsland ? Landmark.QuestGrove : kind)];

    internal static bool TryFind(string name, out Landmark kind)
    {
        int at = Array.IndexOf(All, name);
        kind = (Landmark)Math.Max(at, 0);
        return at >= 0;
    }
}

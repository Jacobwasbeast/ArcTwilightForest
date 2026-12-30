using ArcTwilightForest.Building;
using ArcTwilightForest.Terrain.Features;
using ConsolesForever.Blocks;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal static class CaveSoils
{
    private static readonly Block[] s_rock = { GameBlocks.Stone, TwilightMasonry.Deadrock };
    private static readonly Block[] s_earth = { GameBlocks.Podzol, GameBlocks.CoarseDirt, GameBlocks.Dirt };
    private static readonly Block s_uberous = TwilightRegistry.FindBlock("uberous_soil");

    internal static Feature Dirt { get; } = new SoilPatchFeature(GameBlocks.Dirt, s_rock)
    {
        Smallest = 2, Largest = 5
    };

    internal static Feature Mycelium { get; } = new SoilPatchFeature(GameBlocks.Mycelium, s_rock)
    {
        Smallest = 3, Largest = 5
    };

    internal static Feature Uberous { get; } = new SoilPatchFeature(s_uberous, s_earth)
    {
        Smallest = 2, Largest = 3
    };

    internal static Feature WideUberous { get; } = new SoilPatchFeature(s_uberous, s_earth)
    {
        Smallest = 4, Largest = 8, Depth = 1
    };
}

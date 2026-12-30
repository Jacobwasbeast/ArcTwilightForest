using System;
using ArcTwilightForest.Landmarks.Scatter;
using ArcTwilightForest.Terrain;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.HollowTrees;

internal sealed class HollowOakStyle : ScatteredStyle
{
    private const int Shortest = 32;
    private const int Heights = 64;
    private const int Lowest = 16;
    private const int Radii = 4;

    internal override int Reach => 4;
    internal override LandmarkClearance Clearance => new(0.5f, LandUse.Surface);

    protected override void Lay(LandmarkLayout layout)
    {
        BlockPos foot = layout.Start;
        ForestBiome kind = layout.Ground.GetKind(foot.X, foot.Z);
        int height = Math.Min(Shortest + layout.Random.NextInt(Heights), Level.MaxBuildHeight - foot.Y);
        if (height < Lowest || !CanStand(layout.Ground, foot, kind))
            return;
        layout.Add(new HollowOak(foot, height, 1 + layout.Random.NextInt(Radii), layout.Random.NextLong()));
    }

    private static bool CanStand(GroundLevels ground, BlockPos foot, ForestBiome kind) =>
        kind == ForestBiome.Swamp ||
        ForestPlacement.IsIn(kind, ForestKinds.HollowTrees) && ground.GetFloor(foot.X, foot.Z) == foot.Y;
}

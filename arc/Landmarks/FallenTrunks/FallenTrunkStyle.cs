using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Scatter;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FallenTrunks;

internal sealed class FallenTrunkStyle : ScatteredStyle
{
    private const int SafeDistance = 24;
    private const int SafeStep = 4;
    private const int GroundLines = 4;
    private const int Shortest = 17;
    private const int Lengths = 8;
    private const int ShortestBig = 22;
    private const int BigLengths = 7;

    private static readonly int[] s_radii = { 1, 2, FallenTrunk.BigRadius };

    internal override int Reach => 4;
    internal override int Margin => TrunkGround.Reach;
    internal override LandmarkClearance Clearance => new(0.0f, LandUse.Surface);

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes)
    {
        foreach (LandmarkPiece piece in plan.Pieces)
            shapes.Add(new TrunkGround((FallenTrunk)piece));
    }

    protected override void Lay(LandmarkLayout layout)
    {
        BlockPos corner = layout.Start;
        if (!IsAmongTrees(layout.Ground, corner))
            return;
        Random random = layout.Random;
        var profile = new TrunkProfile(s_radii[random.NextInt(s_radii.Length)]);
        int length = profile.Radius == FallenTrunk.BigRadius
            ? ShortestBig + random.NextInt(BigLengths)
            : Shortest + random.NextInt(Lengths);
        Direction facing = DirectionPlane.Horizontal.GetRandomDirection(random);
        BoundingBox box = FallenTrunk.Frame(corner, facing, profile, length);
        if (profile.Radius > 1)
        {
            int ground = layout.Ground.GetAverage(box.X0, box.Z0, box.X1, box.Z1, GroundLines);
            box.Move(0, ground - corner.Y, 0);
        }

        layout.Add(new FallenTrunk(box, facing, profile, length, random));
    }

    private static bool IsAmongTrees(GroundLevels ground, BlockPos corner)
    {
        for (int x = -SafeDistance; x <= SafeDistance; x += SafeStep)
        {
            for (int z = -SafeDistance; z <= SafeDistance; z += SafeStep)
            {
                if (!ForestPlacement.IsIn(ground.GetKind(corner.X + x, corner.Z + z), ForestKinds.HollowTrees))
                    return false;
            }
        }

        return true;
    }
}

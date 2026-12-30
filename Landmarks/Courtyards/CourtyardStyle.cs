using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class CourtyardStyle : LandmarkStyle
{
    private const int GroundReach = 40;
    private const int GroundLines = 4;
    private const int ChunkEnd = 15;
    private const int Lift = 2;
    private const int PitRise = 3;
    private const int PitPadding = 4;

    internal override int Reach => 5;
    internal override int Margin => GroundMargin;
    internal override LandmarkClearance Clearance => new(3.0f, LandUse.Surface);

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes)
    {
        var floor = new BoundingBox(plan.Bounds);
        floor.Move(0, PitRise, 0);
        shapes.Add(new PyramidPit(floor, PitPadding));
    }

    protected override void Lay(LandmarkLayout layout) => new CourtyardPlanner(layout).Lay();

    protected override int FindHeight(GroundLevels ground, int x, int z)
    {
        int chunkX = x & ~ChunkEnd;
        int chunkZ = z & ~ChunkEnd;
        return ground.GetAverage(chunkX - GroundReach, chunkZ - GroundReach, chunkX + ChunkEnd + GroundReach,
            chunkZ + ChunkEnd + GroundReach, GroundLines) + Lift;
    }
}

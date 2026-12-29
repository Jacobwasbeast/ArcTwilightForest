using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Hills;
using ArcTwilightForest.Landmarks.Shaping;

namespace ArcTwilightForest.Landmarks.Lairs;

internal sealed class HydraLairStyle : LandmarkStyle
{
    private readonly HillSize _size = new() { Level = 2, Height = 17, Spikes = SpikeKinds.HydraLair };

    internal override int Reach => 4;
    internal override LandmarkClearance Clearance => new(2, LandUse.Surface | LandUse.Underground | LandUse.Plants);

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes) =>
        shapes.Add(new HydraMound(plan.Bounds));

    protected override void Lay(LandmarkLayout layout) => layout.Add(new HydraLairPiece(layout.Start, _size));
}

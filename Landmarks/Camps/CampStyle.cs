using ArcTwilightForest.Landmarks.Scatter;
using ArcTwilightForest.Terrain.Decoration;

namespace ArcTwilightForest.Landmarks.Camps;

internal sealed class CampStyle : ScatteredStyle
{
    internal override int Reach => 5;
    internal override int Margin => GroundMargin;
    internal override bool RulesMobs => false;
    internal override LandmarkClearance Clearance => new(1.0f, LandUse.Surface);

    protected override void Lay(LandmarkLayout layout)
    {
        if (ForestPlacement.IsIn(layout.Ground.GetKind(layout.Start.X, layout.Start.Z), ForestKinds.CampSites))
            new CampPlanner(layout).Lay();
    }
}

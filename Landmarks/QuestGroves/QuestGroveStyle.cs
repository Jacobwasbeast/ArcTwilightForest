namespace ArcTwilightForest.Landmarks.QuestGroves;

internal sealed class QuestGroveStyle : LandmarkStyle
{
    private const int CornerOffset = 12;

    internal override int Reach => 3;
    internal override int Margin => GroundMargin;
    internal override LandmarkClearance Clearance => new(2.0f, LandUse.Surface);
    protected override bool FollowsGround => true;

    protected override void Lay(LandmarkLayout layout) =>
        layout.Add(new QuestGrove(layout.Start.Offset(-CornerOffset, 0, -CornerOffset)));
}

namespace ArcTwilightForest.Rendering.Travellers;

internal readonly record struct WingBeat(float PhaseTicks, float Lift, float RightTurn, float Roll,
    float SwingDivisor, float EaseTicks = 4.0f)
{
    internal bool IsSideways { get; init; }
    internal float LeftTurn { get; init; }
}

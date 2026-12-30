namespace ArcTwilightForest.Rendering.Connected;

internal readonly record struct Joint(bool IsJoined, float U, float V, float Width, float Height)
{
    internal const int Count = 5;

    internal const float Whole = 16.0f;
    private const float Half = 8.0f;

    private static readonly Joint[] s_joints =
    {
        new(false, 0.0f, 0.0f, Whole, Whole), new(true, 0.0f, 0.0f, Half, Half), new(true, 0.0f, Half, Half, Half),
        new(true, Half, 0.0f, Half, Half), new(true, Half, Half, Half, Half)
    };

    internal static Joint At(int index) => s_joints[index];

    internal static int Pick(bool first, bool second, bool corner)
    {
        if (corner)
            return 1;
        if (first)
            return second ? 4 : 3;
        return second ? 2 : 0;
    }

    internal float MapU(float u) => U + Width * u / Whole;

    internal float MapV(float v) => V + Height * v / Whole;
}

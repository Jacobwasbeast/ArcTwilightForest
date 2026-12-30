namespace ArcTwilightForest.Rendering.Particles;

internal sealed record SortingLook(float Size, int ShortestLife, int ExtraLife, float Red, float Green, float Blue)
{
    internal static SortingLook Sorted { get; } = new(4.0f, 19, 10, 0.0f, 0.9f, 0.1f);
    internal static SortingLook Transformed { get; } = new(5.0f, 20, 19, 0.38f, 0.82f, 0.82f);
}

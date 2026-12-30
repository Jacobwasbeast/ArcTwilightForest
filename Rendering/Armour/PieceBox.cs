namespace ArcTwilightForest.Rendering.Armour;

internal readonly record struct PieceBox(int U, int V, float X, float Y, float Z, int Width, int Height, int Depth)
{
    internal bool IsMirrored { get; init; }
}

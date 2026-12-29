namespace ArcTwilightForest.Landmarks;

internal sealed class LandmarkRegion
{
    internal LandmarkRegion(LandmarkStyle style, int chunkX, int chunkZ)
    {
        Style = style;
        ChunkX = chunkX;
        ChunkZ = chunkZ;
    }

    internal LandmarkStyle Style { get; }
    internal int ChunkX { get; }
    internal int ChunkZ { get; }
    internal LandmarkPlan Plan { get; set; }
}

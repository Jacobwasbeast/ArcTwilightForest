using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal sealed class LandmarkSite
{
    private const long SeedStepX = 25117L;
    private const long SeedStepZ = 151121L;

    private LandmarkPlan _plan;
    private bool _isPlanned;

    internal LandmarkSite(LandmarkStyle style, int chunkX, int chunkZ)
    {
        Style = style;
        ChunkX = chunkX;
        ChunkZ = chunkZ;
    }

    internal LandmarkStyle Style { get; }
    internal int ChunkX { get; }
    internal int ChunkZ { get; }

    internal LandmarkPlan FindPlan(long seed, GroundLevels ground)
    {
        if (_isPlanned)
            return _plan;
        _isPlanned = true;
        return _plan = Style.Plan(ChunkX, ChunkZ, new Random(seed + ChunkX * SeedStepX + ChunkZ * SeedStepZ), ground);
    }
}

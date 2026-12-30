using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Scatter;

internal abstract class ScatteredStyle : LandmarkStyle
{
    private const int ChunkWidth = 16;

    protected override BlockPos FindStart(int chunkX, int chunkZ, Random random, GroundLevels ground)
    {
        int x = chunkX * ChunkWidth + random.NextInt(ChunkWidth);
        int z = chunkZ * ChunkWidth + random.NextInt(ChunkWidth);
        return new BlockPos(x, ground.GetTop(x, z), z);
    }
}

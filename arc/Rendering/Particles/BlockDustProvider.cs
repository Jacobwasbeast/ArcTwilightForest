using ConsolesForever.Blocks;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Particles.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class BlockDustProvider : ParticleProvider
{
    private readonly Block _block;

    internal BlockDustProvider(Block block) => _block = block;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new TerrainParticle(level, x, y, z, xa, ya, za, _block.DefaultBlockState).Init();
    }
}

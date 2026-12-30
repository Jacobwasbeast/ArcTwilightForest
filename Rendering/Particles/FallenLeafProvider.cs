using System;
using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class FallenLeafProvider : ParticleProvider
{
    private const int Variation = 0x22;

    private readonly ISpriteProvider _sprites;

    internal FallenLeafProvider(ISpriteProvider sprites) => _sprites = sprites;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        int shade = (int)BiomeColors.GetAverageFoliageColor(level, new BlockPos(x, y, z));
        int color = Vary(shade >> 16, level.Random) << 16 | Vary(shade >> 8, level.Random) << 8 |
                    Vary(shade, level.Random);
        return new FallenLeafParticle(level, x, y, z, xa, ya, za, _sprites.GetSprite(level.Random), color);
    }

    private static int Vary(int channel, Random random) =>
        Math.Clamp((channel & 0xFF) + random.NextInt(Variation) - Variation / 2, 0, 0xFF);
}

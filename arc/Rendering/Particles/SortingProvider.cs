using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SortingProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal SortingProvider(ISpriteProvider sprites) => _sprites = sprites;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new SortingParticle(level, x, y, z, xa, ya, za, _sprites.GetSprite(level.Random));
    }
}

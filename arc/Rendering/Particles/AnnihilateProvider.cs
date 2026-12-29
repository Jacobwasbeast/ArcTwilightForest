using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class AnnihilateProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal AnnihilateProvider(ISpriteProvider sprites) => _sprites = sprites;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new AnnihilateParticle(level, x, y, z, xa, ya, za, _sprites.GetSprite(level.Random));
    }
}

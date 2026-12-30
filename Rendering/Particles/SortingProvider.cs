using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SortingProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;
    private readonly SortingLook _look;

    internal SortingProvider(ISpriteProvider sprites, SortingLook look)
    {
        _sprites = sprites;
        _look = look;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new SortingParticle(level, x, y, z, xa, ya, za, _look, _sprites.GetSprite(level.Random));
    }
}

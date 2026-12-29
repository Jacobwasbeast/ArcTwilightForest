using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class ScrapProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;
    private readonly bool _floats;

    internal ScrapProvider(ISpriteProvider sprites, bool floats)
    {
        _sprites = sprites;
        _floats = floats;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        var particle = new ScrapParticle(level, x, y, z, xa, ya, za, _sprites.GetSprite(level.Random));
        return _floats ? particle.Float() : particle;
    }
}

using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SnowProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;
    private readonly bool _lingers;

    internal SnowProvider(ISpriteProvider sprites, bool lingers)
    {
        _sprites = sprites;
        _lingers = lingers;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        TextureAtlasSprite sprite = _sprites.GetSprite(level.Random);
        return _lingers
            ? new GuardianSnowParticle(level, x, y, z, xa, ya, za, sprite)
            : new SnowParticle(level, x, y, z, xa, ya, za, sprite);
    }
}

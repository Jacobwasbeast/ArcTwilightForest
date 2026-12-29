using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Levels;


namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SnowWarningProvider : ParticleProvider
{
    internal const int ShortLife = 50;
    internal const int LongLife = 100;

    private readonly ISpriteProvider _sprites;
    private readonly int _lifetime;

    internal SnowWarningProvider(ISpriteProvider sprites, int lifetime)
    {
        _sprites = sprites;
        _lifetime = lifetime;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new SnowWarningParticle(level, x, y, z, xa, ya, za, _sprites.GetSprite(level.Random), _lifetime);
    }
}
